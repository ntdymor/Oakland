using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FindClosestCommandPost", story: "[Unit] finds nearest [CommandPost]", category: "Action/Units", id: "e67b2775d58d4d2f33987366430ecfed")]
public partial class FindClosestCommandPostAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Unit;
    [SerializeReference] public BlackboardVariable<GameObject> CommandPost;

    [SerializeReference] public BlackboardVariable<float> SearchRadius = new(10);
    [SerializeReference] public BlackboardVariable<BuildingSO> CommandPostBuilding;

    protected override Status OnStart()
    {
        Collider[] colliders = Physics.OverlapSphere(
            Unit.Value.transform.position, 
            SearchRadius, 
            LayerMask.GetMask("Buildings"));

        List<BaseBuilding> nearbyCommandPosts = new();

        foreach(Collider collider in colliders)
        {
            if(collider.TryGetComponent(out BaseBuilding building) && building.unitSO.Equals(CommandPostBuilding.Value))
            {
                nearbyCommandPosts.Add(building);
            }
        }

        if(nearbyCommandPosts.Count == 0)
        {
            return Status.Failure;
        }

        CommandPost.Value = nearbyCommandPosts[0].gameObject;

        return Status.Success;
    }
}

