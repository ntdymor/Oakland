using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PickClosestPointOnCollider", story: "Set [TargetLocation] to the closest point to [Target] on [Collider] .", category: "Action", id: "04189614fee26f1c93b59e5a1d2a7a3c")]
public partial class PickClosestPointOnColliderAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> TargetLocation;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<GameObject> Collider;

    protected override Status OnStart()
    {
        if(Target.Value == null || Collider.Value == null || !Collider.Value.TryGetComponent(out Collider collider)){
            return Status.Failure;
        }

        TargetLocation.Value = collider.ClosestPoint(Target.Value.transform.position);

        return Status.Success;
    }

}

