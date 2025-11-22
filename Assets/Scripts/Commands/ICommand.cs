using UnityEngine;

public interface ICommand
{
    public bool isSingleUnitCommand { get; }
    bool CanHandle(CommandContext context);
    void Handle(CommandContext context);
}
