using UnityEngine;

//[CreateAssetMenu(fileName="Unit", menuName ="Unit/Unit")]
public abstract class AbstractUnitSO : ScriptableObject
{
    [field: SerializeField] public string displayName { get; private set; }
    [field: SerializeField] public int health { get; private set; } = 100;
    [field: SerializeField] public Sprite icon { get; private set; }
    [field: SerializeField] public GameObject prefab { get; private set; }
    [field: SerializeField] public float buildTime { get; private set; } = 5;
    [field: SerializeField] public SupplyCostSO cost { get; private set; }
}
