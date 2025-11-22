using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SamplePosition", story: "Set [TargetLocation] to the closest point on the NavMesh to [Target] .", category: "Action/Navigation", id: "afbae344539abe01c25f975c2f6160f3")]
public partial class SamplePositionAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> TargetLocation;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Radius = new(5);

    protected override Status OnStart()
    {
        if(Target.Value == null || !Target.Value.TryGetComponent(out NavMeshAgent agent))
        {
            return Status.Failure;
        }

        NavMeshQueryFilter queryFilter = new NavMeshQueryFilter();
        queryFilter.agentTypeID = agent.agentTypeID;
        queryFilter.areaMask = agent.areaMask;

        if (NavMesh.SamplePosition(Target.Value.transform.position,
                                    out NavMeshHit hit,
                                    Radius.Value,
                                    queryFilter))
        {
            TargetLocation.Value = hit.position;
            return Status.Running;
        }

        return Status.Failure;
    }
}

