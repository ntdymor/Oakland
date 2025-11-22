using UnityEngine;

[CreateAssetMenu(fileName = "Override Commands", menuName = "Units/Commands/Override Commands", order = 110)]
public class OverrideCommandsCommand : BaseCommand
{
    [field: SerializeField] public BaseCommand[] commands {  get; private set; }

    public override bool CanHandle(CommandContext context)
    {
        return context.commandable != null;
    }

    public override void Handle(CommandContext context)
    {
        context.commandable.SetCommandOverrides(commands);
    }
}
