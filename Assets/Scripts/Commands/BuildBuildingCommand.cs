using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Build Building", menuName = "Units/Commands/Build Building")]
public class BuildBuildingCommand : BaseCommand
{
    [field: SerializeField] public BuildingSO building { get; private set; }
    
    public override bool CanHandle(CommandContext context)
    {
        if(context.commandable is not IBuildingBuilder)
        {
            return false;
        }

        if (context.hit.collider != null)
        {
            return context.hit.collider.TryGetComponent(out BaseBuilding colliderBuilding)
                && building == colliderBuilding.buildingSO
                && (colliderBuilding.progress.state == BuildingProgress.BuildingState.PAUSED || colliderBuilding.progress.state == BuildingProgress.BuildingState.DESTROYED);
        }

        return HasEnoughSupplies() && AllRestrictionsPass(context.hit.point);
    }

    public override void Handle(CommandContext context)
    {
        IBuildingBuilder builder = (IBuildingBuilder)context.commandable;

        if (context.hit.collider != null && context.hit.collider.TryGetComponent(out BaseBuilding contextBuilding))
        {
            builder.ResumeBuilding(contextBuilding);
        }
        else if(HasEnoughSupplies() && AllRestrictionsPass(context.hit.point))
        {
            builder.Build(building, context.hit.point);
        }            
    }

    public override bool IsLocked(CommandContext context)
    {
        return !HasEnoughSupplies();
    }

    private bool HasEnoughSupplies()
    {
        return building.cost.minerals <= Supplies.Minerals && building.cost.gas <= Supplies.Gas;
    }
}
