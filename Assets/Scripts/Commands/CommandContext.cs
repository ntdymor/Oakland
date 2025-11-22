using UnityEngine;

public struct CommandContext
{
    public AbstractCommandable commandable { get; private set; }
    public RaycastHit hit { get; private set; }
    public int unitIndex { get; private set; }

    public CommandContext(AbstractCommandable commandable, RaycastHit hit, int unitIndex = 0)
    {
        this.commandable = commandable;
        this.hit = hit;
        this.unitIndex = unitIndex;
    }
}
