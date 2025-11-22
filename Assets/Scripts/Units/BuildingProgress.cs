using UnityEngine;

[System.Serializable]
public struct BuildingProgress
{
    public enum BuildingState
    {
        BUILDING,
        PAUSED,
        COMPLETED,
        DESTROYED,
        PLACED
    }

    [field: SerializeField] public float startTime {  get; private set; }
    [field: SerializeField] public float progress { get; private set; }
    [field: SerializeField] public BuildingState state { get; private set; }

    public BuildingProgress(BuildingState state,  float startTime, float progress)
    {
        this.state = state;
        this.progress = progress;
        this.startTime = startTime;
    }
}
