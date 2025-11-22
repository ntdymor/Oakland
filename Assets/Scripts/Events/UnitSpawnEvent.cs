using UnityEngine;

public struct UnitSpawnEvent : IEvent
{
    public AbstractUnit Unit {  get; private set; }

    public UnitSpawnEvent(AbstractUnit unit)
    {
        this.Unit = unit;
    }
}
