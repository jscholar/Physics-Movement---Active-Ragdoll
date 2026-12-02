using UnityEngine;

public class CenterOfMassSensor : RagdollSensor
{
    private Vector3 _debugCom = Vector3.zero;
    public override void GetReading(RagdollContext context)
    {
        Vector3 com = MassUtils.GetWorldCenterOfMass(context.rigidbodies);
        _debugCom = com;
        context.readingStore.GetOrCreate<CoMReading>().value = com;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(_debugCom, 0.1f);
    }
}
