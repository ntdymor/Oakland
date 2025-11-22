using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;


[RequireComponent(typeof(Button))]
public class UIActionButton : MonoBehaviour, IUIElement<BaseCommand, UnityAction>, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI textMeshPro;
    [SerializeField] private ToolTip toolTip;

    private bool isActive;
    private RectTransform rectTransform;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();
        Disable();
    }

    public void EnableFor(BaseCommand command, UnityAction onClick)
    {
        button.onClick.RemoveAllListeners();
        SetIcon(command.icon);
        button.interactable = !command.IsLocked(new CommandContext());
        button.onClick.AddListener(onClick);
        isActive = true;
        if (toolTip != null)
        {
            toolTip.SetText(GetToolTipText(command));
        }
    }

    public void Disable()
    {
        SetIcon(null);
        button.interactable = false;
        button.onClick.RemoveAllListeners();
        isActive = false;
        if(toolTip != null)
        {
            toolTip.Hide();
        }
        CancelInvoke();
    }    

    public void SetText(string text)
    {
        this.textMeshPro.text = text;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isActive)
        {
            Invoke(nameof(ShowToolTip), 0.5f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (toolTip == null)
        {
            return;
        }

        CancelInvoke();
        toolTip.Hide();
    }

    private void ShowToolTip()
    {
        if(toolTip == null)
        {
            return;
        }

        toolTip.Show();
        toolTip.rectTransform.position = new Vector2(
            rectTransform.position.x - toolTip.rectTransform.rect.width / 2f,
            rectTransform.position.y + rectTransform.rect.height
        );
    }

    private void SetIcon(Sprite sprite)
    {
        if (sprite == null)
        {
            this.icon.sprite = null;
            this.icon.gameObject.SetActive(false);
        }
        else
        {
            this.icon.sprite = sprite;
            this.icon.gameObject.SetActive(true);
        }
    }

    private string GetToolTipText(BaseCommand command)
    {
        string toolTipText = command.displayName;
        SupplyCostSO supplyCost = null;

        if(command is BuildUnitCommand unitCommand)
        {
            supplyCost = unitCommand.unit.cost;
        }
        else if (command is BuildBuildingCommand buildCommand)
        {
            supplyCost = buildCommand.building.cost;
        }

        if(supplyCost != null)
        {
            if(supplyCost.minerals > 0)
            {
                toolTipText += $"\n{supplyCost.minerals} Minerals";
            }
            if (supplyCost.gas > 0)
            {
                toolTipText += $"\n{supplyCost.gas} Gas";
            }
        }

        return toolTipText;
    }
}
