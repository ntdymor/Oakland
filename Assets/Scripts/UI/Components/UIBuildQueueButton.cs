
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIBuildQueueButton : MonoBehaviour, IUIElement<UnitSO, UnityAction>
{
    private Button button;
    [SerializeField] private Image icon;

    private void Awake()
    {
        button = GetComponent<Button>();
        Disable();
    }

    public void EnableFor(UnitSO item, UnityAction callback)
    {
        button.onClick.RemoveAllListeners();
        button.interactable = true;
        button.onClick.AddListener(callback);
        icon.gameObject.SetActive(true);
        icon.sprite = item.icon;
    }

    public void Disable()
    {
        button.interactable = false;
        button.onClick.RemoveAllListeners();
        icon.gameObject.SetActive(false);
    }
}
