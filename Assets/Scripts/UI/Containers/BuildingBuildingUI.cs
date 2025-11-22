using System.Collections;
using UnityEngine;

public class BuildingBuildingUI : MonoBehaviour, IUIElement<BaseBuilding>
{
    [SerializeField] private UIBuildQueueButton[] unitButtons;
    [SerializeField] private ProgressBar progressBar;

    private Coroutine buildCoroutine;
    private BaseBuilding building;

    public void EnableFor(BaseBuilding item)
    {
        progressBar.SetProgress(0);
        gameObject.SetActive(true);
        building = item;
        building.onQueueUpdated += HandleQueueUpdated;
        SetupUnitButtons();

        buildCoroutine = StartCoroutine(UpdateUnitProgress());
    }

    public void Disable()
    {
        if(building != null)
        {
            building.onQueueUpdated -= HandleQueueUpdated;
        }
        gameObject.SetActive(false);
        building = null;
        buildCoroutine = null;
    }

    private void HandleQueueUpdated(UnitSO[] unitsInQueue)
    {
        if(unitsInQueue.Length == 1 && buildCoroutine == null)
        {
            buildCoroutine = StartCoroutine(UpdateUnitProgress());
        }

        if (building != null)
        {
            SetupUnitButtons();
        }
    }    

    private void SetupUnitButtons()
    {
        int i = 0;
        for (; i < building.queueSize; i++)
        {
            int index = i;
            unitButtons[i].EnableFor(building.queue[i], () => building.CancelBuildingUnit(index));
        }

        for (; i < unitButtons.Length; i++)
        {
            unitButtons[i].Disable();
        }
    }

    private IEnumerator UpdateUnitProgress()
    {
        while(building != null && building.queueSize > 0)
        {
            float startTime = building.currentQueueStartTime;
            float endTime = startTime + building.buildingUnit.buildTime;

            float progress = Mathf.Clamp01((Time.time - startTime) / (endTime - startTime));

            progressBar.SetProgress(progress);
            yield return null;
        }

        buildCoroutine = null;
    }
}
