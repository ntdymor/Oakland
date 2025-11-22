using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BuildBuilding", story: "[Self] builds [BuildingSO] at [TargetLocation] .", category: "Action/Units", id: "86b6de436d2dc9de42dfeecd89ce1966")]
public partial class BuildBuildingAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<BuildingSO> BuildingSO;
    [SerializeReference] public BlackboardVariable<Vector3> TargetLocation;
    [SerializeReference] public BlackboardVariable<BaseBuilding> BuildingUnderConstruction;

    private float startBuildTime;
    private BaseBuilding completedBuilding;
    private Renderer buildingRenderer;
    private Vector3 startPosition;
    private Vector3 endPosition;
    private float targetHealth;

    protected override Status OnStart()
    {
        if (!HasValidInputs())
        {
            return Status.Failure;
        }

        if (BuildingUnderConstruction.Value == null)
        {
            GameObject building = GameObject.Instantiate(BuildingSO.Value.prefab, TargetLocation.Value, Quaternion.identity);

            if (!building.TryGetComponent(out completedBuilding) || completedBuilding.mainRenderer == null)
            {
                return Status.Failure;
            }
        }
        else
        {
            completedBuilding = BuildingUnderConstruction.Value;
        }

        completedBuilding.StartBuilding(Self.Value.GetComponent<IBuildingBuilder>());
        startBuildTime = completedBuilding.progress.startTime;        

        buildingRenderer = completedBuilding.mainRenderer;

        BuildingUnderConstruction.Value = completedBuilding;

        startPosition = TargetLocation.Value - Vector3.up * buildingRenderer.bounds.size.y;
        buildingRenderer.transform.position = startPosition;

        endPosition = TargetLocation.Value;

        Bus<BuildingStartBuildEvent>.Raise(new BuildingStartBuildEvent(completedBuilding));

        return OnUpdate();
    }

    protected override Status OnUpdate()
    {
        float normalizedTime = (Time.time - startBuildTime) / BuildingSO.Value.buildTime;

        targetHealth += Time.deltaTime * (BuildingSO.Value.health / BuildingSO.Value.buildTime);

        if(targetHealth >= 1)
        {
            int healAmount = Mathf.FloorToInt(targetHealth);
            completedBuilding.Heal(healAmount);
            targetHealth -= healAmount;
        }

        buildingRenderer.transform.position = Vector3.Lerp(startPosition, endPosition, normalizedTime);

        return normalizedTime >= 1 ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
        if(CurrentStatus == Status.Success)
        {
            completedBuilding.enabled = true;
        }
    }

    private bool HasValidInputs()
    {
        return Self.Value != null
            && BuildingSO.Value != null
            && BuildingSO.Value.prefab != null;
    }
}

