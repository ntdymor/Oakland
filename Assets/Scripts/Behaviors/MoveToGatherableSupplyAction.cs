using System;
using System.Linq;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveToGatherableSupply", story: "[Agent] moves to [Supply] or nearby not busy Supply", category: "Action/Navigation", id: "20e2d59ab7d2537d7fb480a0b95a10bb")]
public partial class MoveToGatherableSupplyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GatherableSupply> Supply;
    [SerializeReference] public BlackboardVariable<float> SearchRadius = new(7f);

    private NavMeshAgent agent;
    private LayerMask suppliesMask;
    private SupplySO supplySO;

    private Animator animator;

    protected override Status OnStart()
    {
        suppliesMask = LayerMask.GetMask("Supplies");

        if (!HasValidInputs())
        {
            return Status.Failure;
        }

        Agent.Value.TryGetComponent(out animator);

        Vector3 targetPosition;
        targetPosition = GetTargetPosition();        

        agent.SetDestination(targetPosition);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (animator != null)
        {
            animator.SetFloat(AnimationConstants.SPEED, agent.velocity.magnitude);
        }

        if (agent.remainingDistance >= agent.stoppingDistance || agent.pathPending)
        {
            return Status.Running;
        }

        if (Supply.Value != null && !Supply.Value.isBusy && Supply.Value.amount > 0)
        {
            return Status.Success;
        }
        Collider[] colliders = FindNearbyNotBusyColliders();

        if (colliders.Length > 0)
        {
            Array.Sort(colliders, new ClosestColliderComparer(agent.transform.position));

            Supply.Value = colliders[0].GetComponent<GatherableSupply>();
            agent.SetDestination(GetTargetPosition());
            return Status.Running;
        }

        return Status.Failure;
    }

    protected override void OnEnd()
    {
        if (animator != null)
        {
            animator.SetFloat(AnimationConstants.SPEED, 0);
        }
    }

    private bool HasValidInputs()
    {
        if (!Agent.Value.TryGetComponent(out agent) || (Supply.Value == null && supplySO == null))
        {
            return false;
        }

        if (Supply.Value != null)
        {
            supplySO = Supply.Value.supply;
        }
        else
        {
            Collider[] colliders = FindNearbyNotBusyColliders();
            if (colliders.Length > 0)
            {
                Array.Sort(colliders, new ClosestColliderComparer(agent.transform.position));
                Supply.Value = colliders[0].GetComponent<GatherableSupply>();
            }
            else
            {
                return false;
            }
        }
        return true;
    }

    private Collider[] FindNearbyNotBusyColliders()
    {
        return Physics.OverlapSphere(
            agent.transform.position,
            SearchRadius.Value,
            suppliesMask).Where(collider =>
                collider.TryGetComponent(out GatherableSupply supply)
                && !supply.isBusy
                && supply.supply.Equals(supplySO)
                ).ToArray();
    }

    private Vector3 GetTargetPosition()
    {
        Vector3 targetPosition;
        if (Supply.Value.TryGetComponent(out Collider collider))
        {
            targetPosition = collider.ClosestPoint(agent.transform.position);
        }
        else
        {
            targetPosition = Supply.Value.transform.position;
        }

        return targetPosition;
    }
}

