using UnityEngine;

public interface IBuildingBuilder
{
    public GameObject Build(BuildingSO build, Vector3 targetLocation);
    public void CancelBuilding();
    public void ResumeBuilding(BaseBuilding building);
}
