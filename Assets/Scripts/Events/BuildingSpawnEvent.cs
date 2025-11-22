using UnityEngine;

public class BuildingSpawnEvent : IEvent
{
    public BaseBuilding building { get; private set; }

    public BuildingSpawnEvent(BaseBuilding building)
    {
        this.building = building;
    }
}
