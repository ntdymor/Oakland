using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

public class AbstractCommandable : MonoBehaviour, ISelectable
{       
    [field: SerializeField] public int currentHealth { get; protected set; }
    [field: SerializeField] public int maxHealth { get; protected set; }
    [field: SerializeField] public BaseCommand[] availableCommands { get; private set; }

    [SerializeField] private DecalProjector projector;
    [field: SerializeField] public AbstractUnitSO unitSO {  get; private set; }

    public delegate void HealthUpdatedEvent(AbstractCommandable commandable, int lastHealth, int newHealth);
    public event HealthUpdatedEvent OnHealthUpdated;

    private BaseCommand[] initialCommands;

    protected virtual void Start()
    {
        if(unitSO != null)
        {
            

            initialCommands = availableCommands;
        }
    }

    public void Select()
    {
        if (projector != false)
        {
            projector.gameObject.SetActive(true);
        }

        Bus<UnitSelectedEvent>.Raise(new UnitSelectedEvent(this));
    }
    public void Deselect()
    {
        if (projector != false)
        {
            projector.gameObject.SetActive(false);
        }

        SetCommandOverrides(null);

        Bus<UnitDeselectedEvent>.Raise(new UnitDeselectedEvent(this));

    }

    public void SetCommandOverrides(BaseCommand[] commands)
    {
        if(commands == null || commands.Length == 0)
        {
            availableCommands = initialCommands;
        }
        else
        {
            availableCommands = commands;
        }

        Bus<UnitSelectedEvent>.Raise(new UnitSelectedEvent(this));
    }

    public void Heal(int amount)
    {
        int lastHealth = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        OnHealthUpdated?.Invoke(this, lastHealth, currentHealth);
    }
}
