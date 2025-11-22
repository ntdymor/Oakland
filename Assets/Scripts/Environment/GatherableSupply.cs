using UnityEngine;

public class GatherableSupply : MonoBehaviour, IGatherable
{
    [field: SerializeField] public SupplySO supply { get; private set; }
    [field: SerializeField] public int amount { get; private set; }
    [field: SerializeField] public bool isBusy { get; private set; }

    private void Start()
    {
        amount = supply.maxAmount;
    }

    public bool BeginGather()
    {
        if (isBusy)
        {
            return false;
        }
        isBusy = true;
        return true;
    }

    public int EndGather()
    {
        isBusy = false;
        int amountGathered = Mathf.Min(supply.amountPerGather, amount);

        amount -= amountGathered;

        if(amount <= 0)
        {
            Destroy(gameObject);
        }

        return amountGathered;
    }

    public void AbortGather()
    {
        isBusy = false;
    }
}
