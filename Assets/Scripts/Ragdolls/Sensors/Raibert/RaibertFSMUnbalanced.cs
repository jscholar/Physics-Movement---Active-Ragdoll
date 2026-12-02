using UnityEngine;

public class RaibertFSMUnbalanced : RaibertFSMState
{
    private Vector3 start;
    private Vector3 control;
    private Vector3 landing;
    private Transform swingTarget;
    private float progress;

    public override void OnEnter(RagdollContext ragdollContext, RaibertContext raibertContext)
    {
        ragdollContext.readingStore.TryGet<CoMReading>(out var com);
        Vector3 comGround = Vector3.ProjectOnPlane(com.value, Vector3.up);
        Vector3 left = raibertContext.leftFoot.position;
        Vector3 right = raibertContext.rightFoot.position;
        bool swingLeft = Vector3.ProjectOnPlane(left - comGround, Vector3.up).sqrMagnitude
            > Vector3.ProjectOnPlane(right - comGround, Vector3.up).sqrMagnitude;
        start = swingLeft ? left : right;
        Vector3 supportFoot = swingLeft ? right : left;
        swingTarget = swingLeft ? raibertContext.leftFootTarget : raibertContext.rightFootTarget;

        var tuning = raibertContext.characteristicSO;
        Vector3 horizontalVelocity = Vector3.ProjectOnPlane(ragdollContext.rootRigidBody.linearVelocity, Vector3.up);
        Vector3 stride = Vector3.ClampMagnitude(horizontalVelocity * tuning.stepOvercompensation, tuning.strideLength);
        landing = comGround + stride;
        landing.y = supportFoot.y;

        int groundMask = LayerMask.GetMask("Ground");
        float probeHeight = Mathf.Max(tuning.stepHeight, tuning.strideLength);
        if (TryGroundHeight(supportFoot, probeHeight, groundMask, out float supportHeight)
            && TryGroundHeight(landing, probeHeight, groundMask, out float landingHeight)) {
            landing.y = landingHeight + (supportFoot.y - supportHeight);
        }

        control = (start + landing) * 0.5f + Vector3.up * (2f * tuning.stepHeight);
        progress = 0f;
    }

    public override BalanceState Execute(RagdollContext ragdollContext, RaibertContext raibertContext)
    {
        float duration = Mathf.Max(Time.fixedDeltaTime, raibertContext.characteristicSO.stepInterval);
        progress = Mathf.Clamp01(progress + Time.fixedDeltaTime / duration);
        swingTarget.position = QuadraticBezier(start, control, landing, progress);
        return progress < 1f ? BalanceState.Unbalanced : BalanceState.Balanced;
    }

    private static bool TryGroundHeight(Vector3 point, float height, int mask, out float groundHeight)
    {
        bool found = Physics.Raycast(point + Vector3.up * height, Vector3.down, out var hit,
            2f * height, mask, QueryTriggerInteraction.Ignore);
        groundHeight = hit.point.y;
        return found;
    }

    public static Vector3 QuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        return Vector3.Lerp(Vector3.Lerp(p0, p1, t), Vector3.Lerp(p1, p2, t), t);
    }
}
