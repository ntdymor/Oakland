using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GatherSupplies", story: "[Unit] gathers [Amount] supplies from [GatherableSupplies] .", category: "Action/Units", id: "3708c1e0d9377b646924d7c0198ab90d")]
public partial class GatherSuppliesAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Unit;
    [SerializeReference] public BlackboardVariable<int> Amount;
    [SerializeReference] public BlackboardVariable<GatherableSupply> GatherableSupplies;

    [SerializeReference] public BlackboardVariable<SupplySO> supplySO;

    private Animator animator;
    private float enterTime;

    protected override Status OnStart()
    {
        if (GatherableSupplies.Value == null)
        {
            return Status.Failure;
        }

        enterTime = Time.time;

        if(Unit.Value.TryGetComponent(out animator))
        {
            animator.SetBool(AnimationConstants.IS_GATHERING, true);
        }

        GatherableSupplies.Value.BeginGather();
        supplySO.Value = GatherableSupplies.Value.supply;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (GatherableSupplies.Value.supply.baseGatherTime + enterTime <= Time.time)
        {
            //Amount.Value = GatherableSupplies.Value.EndGather();
            return Status.Success;
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (animator != null)
        {
            animator.SetBool(AnimationConstants.IS_GATHERING, false);
        }

        if (GatherableSupplies.Value == null)
        {
            return;
        }

        if (CurrentStatus == Status.Success)
        {
            Amount.Value = GatherableSupplies.Value.EndGather();
        }
        else
        {
            GatherableSupplies.Value.AbortGather();
        }
    }


}

