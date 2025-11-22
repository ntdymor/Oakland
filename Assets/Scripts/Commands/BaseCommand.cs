using System.Linq;
using UnityEngine;

public abstract class BaseCommand : ScriptableObject, ICommand
{
    [field: SerializeField] public string displayName { get; private set; } = "Command";
    [field: SerializeField] public Sprite icon { get; private set; }
    [field: Range(0,8)] [field: SerializeField] public int slot { get; private set; }
    [field: SerializeField] public bool isSingleUnitCommand { get; private set; } = false;
    [field: SerializeField] public bool requiresClickToActivate { get; private set; } = true;
    [field: SerializeField] public GameObject ghostPrebab { get; private set; }
    [field: SerializeField] public BuildingRestrictionSO[] restrictions { get; private set; }


    public abstract bool CanHandle(CommandContext context);
    public abstract void Handle(CommandContext context);
    public virtual bool IsLocked(CommandContext context)
    {
        return false;
    }

    public bool AllRestrictionsPass(Vector3 point)
    {
        if (restrictions.Length == 0)
        {
            return true;
        }

        return restrictions.All(restriction => restriction.CanPlace(point));
    }
}
