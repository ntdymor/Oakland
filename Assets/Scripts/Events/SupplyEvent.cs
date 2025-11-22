using UnityEngine;

public struct SupplyEvent : IEvent
{
    public int amount { get; private set; }
    public SupplySO supply {  get; private set; }

    public SupplyEvent(int amount, SupplySO supply)
    {
        this.amount = amount;
        this.supply = supply;
    }
}
