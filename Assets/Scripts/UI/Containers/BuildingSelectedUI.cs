using UnityEngine;
using UnityEngine.UIElements;

public class BuildingSelectedUI : MonoBehaviour, IUIElement<BaseBuilding>
{
    [SerializeField] private SingleUnitSelectedUI singleUnitSelectedUI;
    [SerializeField] private BuildingBuildingUI buildingBuildingUI;
    [SerializeField] private BuildingUnderConstructionUI underConstructionUI;

    private BaseBuilding selectedBuilding;

    private void Start()
    {
        buildingBuildingUI.Disable();
        underConstructionUI.Disable();
    }

    public void EnableFor(BaseBuilding building)
    {

        selectedBuilding = building;

        selectedBuilding.onQueueUpdated -= OnBuildingQueueUpdated;
        selectedBuilding.onQueueUpdated += OnBuildingQueueUpdated;

        if (building.progress.state == BuildingProgress.BuildingState.PLACED)
        {
            underConstructionUI.Disable();
            buildingBuildingUI.Disable();
            Bus<BuildingStartBuildEvent>.OnEvent -= HandleBuildingStart;
            Bus<BuildingStartBuildEvent>.OnEvent += HandleBuildingStart;
        }
        else if (building.progress.state == BuildingProgress.BuildingState.COMPLETED)
        {
            underConstructionUI.Disable();
            OnBuildingQueueUpdated();
        }
        else
        {
            underConstructionUI.EnableFor(building);
            singleUnitSelectedUI.Disable();
            buildingBuildingUI.Disable();
            Bus<BuildingSpawnEvent>.OnEvent += HandleBuildingSpawn;
        }
    }

    public void Disable()
    {
        underConstructionUI.Disable();
        singleUnitSelectedUI.Disable();
        buildingBuildingUI.Disable();
        Bus<BuildingSpawnEvent>.OnEvent -= HandleBuildingSpawn;
        Bus<BuildingStartBuildEvent>.OnEvent -= HandleBuildingStart;
        if (selectedBuilding != null)
        {
            selectedBuilding.onQueueUpdated -= OnBuildingQueueUpdated;
        }
        selectedBuilding = null;
    }    

    private void OnBuildingQueueUpdated(AbstractUnitSO[] _ = null)
    {
        if (selectedBuilding.queueSize == 0)
        {
            singleUnitSelectedUI.EnableFor(selectedBuilding);
            buildingBuildingUI.Disable();
        }
        else
        {
            buildingBuildingUI.EnableFor(selectedBuilding);
            singleUnitSelectedUI.Disable();
        }
    }

    private void HandleBuildingStart(BuildingStartBuildEvent evt)
    {
        Bus<BuildingSpawnEvent>.OnEvent -= HandleBuildingSpawn;
        EnableFor(evt.building);        
    }

    private void HandleBuildingSpawn(BuildingSpawnEvent evt)
    {
        if(evt.building == selectedBuilding)
        {
            Bus<BuildingSpawnEvent>.OnEvent -= HandleBuildingSpawn;
            OnBuildingQueueUpdated();
            underConstructionUI.Disable();

        }
    }

}
