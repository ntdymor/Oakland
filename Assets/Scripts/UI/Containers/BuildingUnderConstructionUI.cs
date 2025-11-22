using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class BuildingUnderConstructionUI : MonoBehaviour, IUIElement<BaseBuilding>
{
    [SerializeField] private TextMeshProUGUI unitName;
    [SerializeField] private ProgressBar progressBar;
    public void EnableFor(BaseBuilding building)
    {
        gameObject.SetActive(true);
        unitName.SetText(building.buildingSO.displayName);
        progressBar.SetProgress(0f);
        StartCoroutine(AnimateBuildingProgress(building));
    }

    public void Disable()
    {
        gameObject.SetActive(false);
    }
    
    private IEnumerator AnimateBuildingProgress(BaseBuilding building)
    {
        while (enabled && building.progress.progress < 1)
        {
            if (building.progress.state != BuildingProgress.BuildingState.BUILDING)
            {
                yield return null;
                continue;
            }

            float startTime = building.progress.startTime;
            float endTime = startTime + building.buildingSO.buildTime;
            progressBar.SetProgress(Mathf.Clamp01((Time.time - startTime) / (endTime - startTime)));
            yield return null;
        }
    }
}
