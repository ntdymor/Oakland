using UnityEngine;

[CreateAssetMenu(fileName = "Stop Command", menuName = "Units/Commands/Stop", order = 101)]
public class StopCommand : BaseCommand
{
    public override bool CanHandle(CommandContext context)
    {
        return context.commandable is AbstractUnit;
    }

    public override void Handle(CommandContext context)
    {
        AbstractUnit unit = (AbstractUnit)context.commandable;
        unit.Stop();
    }
}
