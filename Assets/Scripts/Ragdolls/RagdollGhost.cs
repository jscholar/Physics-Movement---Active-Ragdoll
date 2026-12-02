using UnityEngine;

/**
 * Attach to Ragdoll to create a ghost rig
 */
public class RagdollGhost : MonoBehaviour
{
    [SerializeField]
    private Transform ragdollModelRoot;
    public Transform RagdollModelRoot { get => ragdollModelRoot; private set => ragdollModelRoot = value; }

    [SerializeField]
    private Transform ghostRigWrapper;
    public Transform GhostRigRoot { get => ghostRigWrapper; set => ghostRigWrapper = value; }

    [SerializeField]
    private Transform physicsRigRoot;
    public Transform PhysicsRigRoot { get => physicsRigRoot; set => physicsRigRoot = value; }
}
