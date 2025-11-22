using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class ActionsUI : MonoBehaviour, IUIElement<HashSet<AbstractCommandable>>
{
    [SerializeField] private UIActionButton[] actionButtons;

    /*
    private void Awake()
    {
        Bus<UnitSelectedEvent>.OnEvent += HandleUnitSelected;
        Bus<UnitDeselectedEvent>.OnEvent += HandleUnitDeselected;        
    }
    */

    public void EnableFor(HashSet<AbstractCommandable> selectedUnits)
    {
        RefreshButtons(selectedUnits);
    }

    public void Disable()
    {
        foreach (UIActionButton button in actionButtons)
        {
            button.Disable();
        }
    }

    /*
    private void Start()
    {
        
    }
    */

    /*private void OnDestroy()
    {
        Bus<UnitSelectedEvent>.OnEvent -= HandleUnitSelected;
        Bus<UnitDeselectedEvent>.OnEvent -= HandleUnitDeselected;
    }
    */

    /*
    private void HandleUnitSelected(UnitSelectedEvent evt)
    {
        if(evt.Unit is AbstractCommandable commandable)
        {
            selectedUnits.Add(commandable);
            RefreshButtons();
        }
    }

    private void HandleUnitDeselected(UnitDeselectedEvent evt)
    {
        if (evt.Unit is AbstractCommandable commandable)
        {
            selectedUnits.Remove(commandable);
            RefreshButtons();
        }
    }
    */

    private void RefreshButtons(HashSet<AbstractCommandable> selectedUnits)
    {
        HashSet<BaseCommand> availableActions = new HashSet<BaseCommand>(9);
        foreach (AbstractCommandable commandable in selectedUnits)
        {
            if (commandable.availableCommands != null)
            {
                availableActions.UnionWith(commandable.availableCommands);
            }
        }

        for (int i = 0; i < actionButtons.Length; i++)
        {
            BaseCommand actionForSlot = availableActions.Where(action => action.slot == i).FirstOrDefault();

            if(actionForSlot != null)
            {
                actionButtons[i].EnableFor(actionForSlot, HandleClick(actionForSlot));
            }
            else
            {
                actionButtons[i].Disable();
            }
        }
    }

    private UnityAction HandleClick(BaseCommand action)
    {
        return () => Bus<CommandSelectionEvent>.Raise(new CommandSelectionEvent(action));
    }

    
}
