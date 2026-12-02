public abstract class RaibertFSMState
{
    public virtual void OnEnter(RagdollContext ragdollContext, RaibertContext raibertContext)
    {
    }

    public abstract BalanceState Execute(RagdollContext ragdollContext, RaibertContext raibertContext);
}
