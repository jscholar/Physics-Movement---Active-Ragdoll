using System;
using UnityEngine;

public class FootPlantingMotor : RagdollMotor
{
    [Serializable]
    private class Leg
    {
        public Transform physicalFoot;
        public Transform ghostFoot;

        private Transform thigh;
        private Transform shin;
        private Rigidbody thighBody;
        private Rigidbody shinBody;
        private CharacterJoint hipJoint;
        private CharacterJoint kneeJoint;
        private Vector3 localBendDirection;
        private float thighLength;
        private float shinLength;

        public void Initialize(Transform modelRoot)
        {
            shin = physicalFoot.parent;
            thigh = shin.parent;
            thighBody = thigh.GetComponent<Rigidbody>();
            shinBody = shin.GetComponent<Rigidbody>();
            hipJoint = thigh.GetComponent<CharacterJoint>();
            kneeJoint = shin.GetComponent<CharacterJoint>();

            Vector3 hipToFoot = physicalFoot.position - thigh.position;
            Vector3 bendDirection = Vector3.ProjectOnPlane(shin.position - thigh.position, hipToFoot);
            localBendDirection = bendDirection.sqrMagnitude > 0.000001f
                ? modelRoot.InverseTransformDirection(bendDirection.normalized) : Vector3.forward;
            thighLength = Vector3.Distance(thigh.position, shin.position);
            shinLength = Vector3.Distance(shin.position, physicalFoot.position);
        }

        public void Drive(Vector3 target, Transform modelRoot, MotorOutput output, float spring, float damping, float maxTorque)
        {
            Vector3 hip = thigh.position;
            Vector3 reach = target - hip;
            Vector3 direction = reach.sqrMagnitude > 0.000001f ? reach.normalized : (physicalFoot.position - hip).normalized;
            float distance = Mathf.Clamp(reach.magnitude,
                Mathf.Abs(thighLength - shinLength) + 0.0001f, thighLength + shinLength - 0.0001f);
            Vector3 bend = Vector3.ProjectOnPlane(modelRoot.TransformDirection(localBendDirection), direction);
            if (bend.sqrMagnitude < 0.000001f) {
                bend = Vector3.ProjectOnPlane(shin.position - hip, direction);
            }
            if (bend.sqrMagnitude < 0.000001f) {
                bend = Vector3.Cross(direction, Mathf.Abs(direction.y) < 0.9f ? Vector3.up : Vector3.right);
            }

            float along = (thighLength * thighLength - shinLength * shinLength + distance * distance) / (2f * distance);
            float offset = Mathf.Sqrt(Mathf.Max(0f, thighLength * thighLength - along * along));
            Vector3 goalThigh = direction * along + bend.normalized * offset;
            Vector3 goalShin = direction * distance - goalThigh;

            Transform ghostShin = ghostFoot.parent;
            Transform ghostThigh = ghostShin.parent;
            ghostThigh.position = hip;
            ghostThigh.rotation = Quaternion.FromToRotation(ghostShin.position - hip, goalThigh) * ghostThigh.rotation;
            ghostShin.rotation = Quaternion.FromToRotation(ghostFoot.position - ghostShin.position, goalShin) * ghostShin.rotation;

            DriveJoint(hipJoint, thighBody, shin.position - hip, goalThigh, output, spring, damping, maxTorque);
            DriveJoint(kneeJoint, shinBody, physicalFoot.position - shin.position, goalShin, output, spring, damping, maxTorque);
        }

        private static void DriveJoint(CharacterJoint joint, Rigidbody body, Vector3 current, Vector3 desired,
            MotorOutput output, float spring, float damping, float maxTorque)
        {
            Quaternion error = Quaternion.FromToRotation(current, desired);
            error.ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f) angle -= 360f;

            Rigidbody parent = joint.connectedBody;
            Vector3 relativeVelocity = body.angularVelocity - parent.angularVelocity;
            Vector3 torque = Vector3.ClampMagnitude(axis * (angle * Mathf.Deg2Rad * spring) - relativeVelocity * damping, maxTorque);
            output.localizedForces.Add(new LocalizedForce {
                rb = body, force = torque, forceType = ForceType.Torque, forceMode = ForceMode.Force
            });
            output.localizedForces.Add(new LocalizedForce {
                rb = parent, force = -torque, forceType = ForceType.Torque, forceMode = ForceMode.Force
            });
        }
    }

    [SerializeField] private RaibertBalancerSensor balancer;
    [SerializeField] private Transform modelRoot;
    [SerializeField] private Leg leftLeg;
    [SerializeField] private Leg rightLeg;
    [SerializeField, Min(0f)] private float spring = 35f;
    [SerializeField, Min(0f)] private float damping = 5f;
    [SerializeField, Min(0f)] private float maxTorque = 45f;

    private void Start()
    {
        leftLeg.Initialize(modelRoot);
        rightLeg.Initialize(modelRoot);
    }

    public override void FixedUpdateMotor(RagdollContext context, MotorOutput output)
    {
        if (!balancer.isActiveAndEnabled || !balancer.TargetsInitialized) return;

        leftLeg.Drive(balancer.LeftTargetPosition, modelRoot, output, spring, damping, maxTorque);
        rightLeg.Drive(balancer.RightTargetPosition, modelRoot, output, spring, damping, maxTorque);
    }
}
