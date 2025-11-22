using UnityEngine;

public class CommandSelectionEvent : IEvent
{
    public BaseCommand command { get; }

    public CommandSelectionEvent(BaseCommand command)
    {
        this.command = command;
    }
}
