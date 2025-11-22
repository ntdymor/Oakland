using UnityEngine;

[CreateAssetMenu(fileName = "Gather Action", menuName = "Units/Commands/Gather", order = 105)]
public class GatherCommand : BaseCommand
{
    [SerializeField] private AbstractUnitSO commandPostSO;
    public override bool CanHandle(CommandContext context)
    {
        return context.commandable is Worker 
            && context.hit.collider != null 
            && (context.hit.collider.TryGetComponent(out GatherableSupply _) 
                || IsCommandPost(context.hit.collider));
    }

    public override void Handle(CommandContext context)
    {
        Worker worker = context.commandable as Worker;

        if(context.hit.collider.TryGetComponent(out GatherableSupply supply))
        {
            worker.Gather(supply);
        }
        else if (IsCommandPost(context.hit.collider) && worker.hasSupplies)
        {
            worker.ReturnSupplies(context.hit.collider.gameObject);
        }
        else
        {
            worker.MoveTo(context.hit.collider.gameObject.transform.position);
        }

        
    }

    private bool IsCommandPost(Collider collider)
    {
        return collider.TryGetComponent(out BaseBuilding building) && building.unitSO.Equals(commandPostSO);
    }
}
