using TMPro;
using UnityEngine;

public class SingleUnitSelectedUI : MonoBehaviour, IUIElement<AbstractCommandable>
{
    [SerializeField] private TextMeshProUGUI unitName;
    public void EnableFor(AbstractCommandable commandable)
    {
        gameObject.SetActive(true);
        unitName.SetText(commandable.unitSO.displayName);
    }

    public void Disable()
    {
        gameObject.SetActive(false);
    }    
}
