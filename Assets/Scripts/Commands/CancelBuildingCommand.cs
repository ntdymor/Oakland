using UnityEngine;

[CreateAssetMenu(fileName = "Cancel Building", menuName = "Units/Commands/Cancel Building")]
public class CancelBuildingCommand : BaseCommand
{
    public override bool CanHandle(CommandContext context)
    {
        return context.commandable is IBuildingBuilder;
    }

    public override void Handle(CommandContext context)
    {
        IBuildingBuilder buildingBuilder = context.commandable as IBuildingBuilder;
        buildingBuilder.CancelBuilding();
    }
}
