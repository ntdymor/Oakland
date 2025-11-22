using UnityEngine;

[CreateAssetMenu(fileName = "Build Unit", menuName = "Buildings/Commands/Build Unit", order = 120)]
public class BuildUnitCommand : BaseCommand
{
    [field:SerializeField] public UnitSO unit { get; private set; }


    public override bool CanHandle(CommandContext context)
    {
        return context.commandable is BaseBuilding && HasEnoughSupplies();
    }

    public override void Handle(CommandContext context)
    {
        if (!HasEnoughSupplies())
        {
            return;
        }

        BaseBuilding building = (BaseBuilding)context.commandable;
        building.BuildUnit(unit);
    }

    public override bool IsLocked(CommandContext context)
    {
        return !HasEnoughSupplies();
    }

    private bool HasEnoughSupplies()
    {
        return unit.cost.minerals <= Supplies.Minerals && unit.cost.gas <= Supplies.Gas;
    }

}
