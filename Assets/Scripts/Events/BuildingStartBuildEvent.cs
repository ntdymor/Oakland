using UnityEngine;

public class BuildingStartBuildEvent : IEvent
{
    public BaseBuilding building { get; private set; }

    public BuildingStartBuildEvent(BaseBuilding building)
    {
        this.building = building;
    }
}
