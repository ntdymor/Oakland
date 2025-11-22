using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetNavMeshAgentEnabled", story: "[Self] sets NavMeshAgent active status to [Active] .", category: "Action/Navigation", id: "a0a0ea7915202a64db09784f3a96b131")]
public partial class SetNavMeshAgentEnabledAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<bool> Active;

    protected override Status OnStart()
    {
        if(Self.Value == null || !Self.Value.TryGetComponent(out NavMeshAgent agent))
        {
            return Status.Failure;
        }

        agent.enabled = Active.Value;

        return Status.Success;
    }
}

