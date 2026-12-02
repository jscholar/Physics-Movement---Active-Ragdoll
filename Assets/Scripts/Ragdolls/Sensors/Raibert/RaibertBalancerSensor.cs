using System;
using UnityEngine;

[Serializable]
public struct RaibertContext
{
    public Transform leftFoot;
    public Transform rightFoot;
    public Transform leftFootTarget;
    public Transform rightFootTarget;
    public RaibertCharacteristicSO characteristicSO;
}

public class RaibertBalancerSensor : RagdollSensor
{
    [SerializeField]
    private RaibertContext raibertContext;

    [SerializeField]
    private BalanceState currentState;

    private RaibertFSMState raibertFSM;
    private Vector3 leftTargetPosition;
    private Vector3 rightTargetPosition;

    public bool TargetsInitialized => raibertFSM != null;
    public Vector3 LeftTargetPosition => leftTargetPosition;
    public Vector3 RightTargetPosition => rightTargetPosition;

    public override void GetReading(RagdollContext context)
    {
        if (!isActiveAndEnabled || !context.rootRigidBody || !raibertContext.characteristicSO
            || !raibertContext.leftFoot || !raibertContext.rightFoot
            || !raibertContext.leftFootTarget || !raibertContext.rightFootTarget
            || !context.readingStore.TryGet<CoMReading>(out _)) {
            return;
        }

        if (!TargetsInitialized) {
            raibertFSM = new RaibertFSMBalanced();
            currentState = BalanceState.Balanced;
            leftTargetPosition = raibertContext.leftFoot.position;
            rightTargetPosition = raibertContext.rightFoot.position;
        }

        // Restore the world-space targets before evaluation because their parents can move.
        raibertContext.leftFootTarget.position = leftTargetPosition;
        raibertContext.rightFootTarget.position = rightTargetPosition;
        var state = raibertFSM.Execute(context, raibertContext);
        leftTargetPosition = raibertContext.leftFootTarget.position;
        rightTargetPosition = raibertContext.rightFootTarget.position;

        if (state != currentState) {
            currentState = state;
            raibertFSM = state == BalanceState.Unbalanced ? new RaibertFSMUnbalanced() : new RaibertFSMBalanced();
            raibertFSM.OnEnter(context, raibertContext);
        }

        context.readingStore.GetOrCreate<RaibertSensorReading>().balanceState = currentState;
    }

    private void OnDrawGizmos()
    {
        if (!TargetsInitialized) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(leftTargetPosition, 0.1f);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(rightTargetPosition, 0.1f);
    }
}
