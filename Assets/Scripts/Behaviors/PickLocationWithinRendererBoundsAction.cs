using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PickLocationWithinRendererBounds", story: "Set [TargetLocation] to a random point within [BuildingUnderConstruction] .", category: "Action", id: "5e7e4f8818a6d5146b82390ac3ea0b6f")]
public partial class PickLocationWithinRendererBoundsAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> TargetLocation;
    [SerializeReference] public BlackboardVariable<BaseBuilding> BuildingUnderConstruction;

    protected override Status OnStart()
    {
        if(BuildingUnderConstruction == null || BuildingUnderConstruction.Value.mainRenderer == null)
        {
            return Status.Failure;
        }

        Renderer renderer = BuildingUnderConstruction.Value.mainRenderer;
        Bounds bounds = renderer.bounds;

        TargetLocation.Value = new Vector3(
            UnityEngine.Random.Range(bounds.min.x, bounds.max.x),
            TargetLocation.Value.y,
            UnityEngine.Random.Range(bounds.min.z, bounds.max.z)
        );

        return Status.Success;
    }
}

