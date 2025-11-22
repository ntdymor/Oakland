using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class BaseBuilding : AbstractCommandable
{
    public int queueSize => buildingQueue.Count;
    public UnitSO[] queue => buildingQueue.ToArray();
    [field: SerializeField] public float currentQueueStartTime { get; private set; }
    [field: SerializeField] public UnitSO buildingUnit { get; private set; }
    [field: SerializeField] public MeshRenderer mainRenderer { get; private set; }
    [field: SerializeField] public BuildingProgress progress { get; private set; } = new(BuildingProgress.BuildingState.PLACED, 0, 0);
    [field: SerializeField] public BuildingSO buildingSO { get; private set; }

    [SerializeField] private Material primaryMaterial;
    [SerializeField] private NavMeshObstacle navMeshObstacle;

    
    public delegate void QueueUpdatedEvent(UnitSO[] unitsInQueue);
    public event QueueUpdatedEvent onQueueUpdated;


    
    private List<UnitSO> buildingQueue = new(MAX_QUEUE_SIZE);
    private IBuildingBuilder unitBuildingThis;

    private const int MAX_QUEUE_SIZE = 5;

    private void Awake()
    {
        buildingSO = unitSO as BuildingSO;
        maxHealth = buildingSO.health;
    }

    protected override void Start()
    {
        base.Start();
        if (mainRenderer != null)
        {
            mainRenderer.material = primaryMaterial;
        }
        progress = new BuildingProgress(BuildingProgress.BuildingState.COMPLETED, progress.startTime, 1);
        unitBuildingThis = null;
        Bus<UnitDeathEvent>.OnEvent -= HandleDeathEvent;
        Bus<BuildingSpawnEvent>.Raise(new BuildingSpawnEvent(this));
    }

    public void BuildUnit(UnitSO unit)
    {
        if(buildingQueue.Count == MAX_QUEUE_SIZE)
        {
            Debug.LogError("BuildUnit called when queue was already full. This is not supported!");
            return;
        }

        UpdateSuppliesWithCost(unit, false);

        buildingQueue.Add(unit);
        if (buildingQueue.Count == 1)
        {
            StartCoroutine(DoBuildUnit());
        }
        else
        {
            onQueueUpdated?.Invoke(buildingQueue.ToArray());
        }
    }

    public void CancelBuildingUnit(int index)
    {
        if(index < 0 || index > buildingQueue.Count)
        {
            Debug.LogError("Attempting to cancel building unit outside bounds of queue!");
            return;
        }

        AbstractUnitSO unitForRefund = buildingQueue[index];
        UpdateSuppliesWithCost(unitForRefund, true);

        buildingQueue.RemoveAt(index);
        if (index == 0)
        {
            StopAllCoroutines();

            if(buildingQueue.Count > 0)
            {
                StartCoroutine(DoBuildUnit());
            }
            else
            {
                onQueueUpdated?.Invoke(buildingQueue.ToArray());
            }
        }
        else
        {            
            onQueueUpdated?.Invoke(buildingQueue.ToArray());
        }
    }

    public void StartBuilding(IBuildingBuilder buildingBuilder)
    {
        Awake();
        unitBuildingThis = buildingBuilder;
        mainRenderer.material = buildingSO.placementMaterial;

        progress = new BuildingProgress(
            BuildingProgress.BuildingState.BUILDING,
            Time.time - buildingSO.buildTime * progress.progress,
            progress.progress
        );

        if(progress.progress == 0)
        {
            Heal(1);
        }

        Bus<UnitDeathEvent>.OnEvent -= HandleDeathEvent;
        Bus<UnitDeathEvent>.OnEvent += HandleDeathEvent;
    }

    private void HandleDeathEvent(UnitDeathEvent evt)
    {
        if (evt.Unit.TryGetComponent(out IBuildingBuilder buildingBuilder) && buildingBuilder == unitBuildingThis)
        {
            progress = new BuildingProgress(
                BuildingProgress.BuildingState.PAUSED,
                progress.startTime,
                (Time.time - progress.startTime) / buildingSO.buildTime
            );
            Bus<UnitDeathEvent>.OnEvent -= HandleDeathEvent;
        }
    }

    private IEnumerator DoBuildUnit()
    {
        while (buildingQueue.Count > 0)
        {
            buildingUnit = buildingQueue[0];
            currentQueueStartTime = Time.time;

            onQueueUpdated?.Invoke(buildingQueue.ToArray());

            yield return new WaitForSeconds(buildingUnit.buildTime);

            Instantiate(buildingUnit.prefab, transform.position, Quaternion.identity);
            buildingQueue.RemoveAt(0);
        }

        onQueueUpdated?.Invoke(buildingQueue.ToArray());
    }

    private void OnDestroy()
    {
        Bus<UnitDeathEvent>.OnEvent -= HandleDeathEvent;
    }

    private void UpdateSuppliesWithCost(AbstractUnitSO unitForSupplyUpdate, bool refund)
    {
        int valModifier = (refund ? 1 : -1); 

        Bus<SupplyEvent>.Raise(new SupplyEvent(valModifier * unitForSupplyUpdate.cost.minerals, unitForSupplyUpdate.cost.mineralsSO));
        Bus<SupplyEvent>.Raise(new SupplyEvent(valModifier * unitForSupplyUpdate.cost.gas, unitForSupplyUpdate.cost.gasSO));
    }

}
