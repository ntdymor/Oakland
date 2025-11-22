using System;
using TMPro;
using UnityEngine;

public class ToolTip : MonoBehaviour
{
    [field: SerializeField] public RectTransform rectTransform { get; private set; }
    [SerializeField] private TextMeshProUGUI toolTipText;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void SetText(string text)
    {
        toolTipText.SetText(text);        
        Vector2 preferredSize = toolTipText.GetPreferredValues();
        rectTransform.sizeDelta = new Vector2(preferredSize.x + 50, preferredSize.y + 5);
        gameObject.SetActive(true);
        gameObject.SetActive(false); // THis has to be done in order to 'fix' an issue where overridden action have a huge tooltip when activated after the initial action button was moused over...
    }

    public void Show()
    {
        Vector2 preferredSize = toolTipText.GetPreferredValues();
        rectTransform.sizeDelta = new Vector2(preferredSize.x + 50, preferredSize.y + 5);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
