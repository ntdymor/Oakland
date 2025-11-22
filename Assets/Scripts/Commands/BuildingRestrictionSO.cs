using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "Building Restriction", menuName = "Buildings/Restrictions", order = 7)]
public class BuildingRestrictionSO : ScriptableObject
{
    [field: SerializeField] public float radius { get; private set; } = 1f;
    [field: SerializeField] public LayerMask layerMask { get; private set; }
    [field: SerializeField] public OverlapStyle hitDetectionShape { get; private set; } = OverlapStyle.SPHERE;

    [field: SerializeField] public bool mustBeFullyOnNavMesh { get; private set; } = true;
    [field: SerializeField] public int navMeshAgentTypeId { get; private set; }
    [field: SerializeField] public float navMeshTolerance { get; private set; } = 0.1f;
    [field: SerializeField] public Vector3 extents { get; private set; } = Vector3.one;

    private Collider[] hitColliders = new Collider[1];

    public bool CanPlace(Vector3 position)
    {
        int hits = 0;
        switch (hitDetectionShape) { 
            case OverlapStyle.SPHERE:
                hits = Physics.OverlapSphereNonAlloc(position, radius, hitColliders, layerMask);
                break;
            case OverlapStyle.BOX:
                hits = Physics.OverlapBoxNonAlloc(position, extents, hitColliders, Quaternion.identity, layerMask);
                break;
        }

        if (mustBeFullyOnNavMesh)
        {
            NavMeshQueryFilter queryFilter = new()
            {
                areaMask = NavMesh.AllAreas,
                agentTypeID = navMeshAgentTypeId
            };
            bool isOnNevMesh = IsFullyOnNavMesh(position, queryFilter);

            return hits == 0 && isOnNevMesh;
        }
        return hits == 0;
    }

    private bool IsFullyOnNavMesh(Vector3 position, NavMeshQueryFilter queryFilter)
    {
        bool isOnNevMesh = NavMesh.SamplePosition(position, out NavMeshHit _, navMeshTolerance, queryFilter);

        isOnNevMesh = isOnNevMesh && NavMesh.SamplePosition(position + new Vector3(extents.x, 0, extents.z), out NavMeshHit _, navMeshTolerance, queryFilter);
        isOnNevMesh = isOnNevMesh && NavMesh.SamplePosition(position + new Vector3(extents.x, 0, -extents.z), out NavMeshHit _, navMeshTolerance, queryFilter);

        isOnNevMesh = isOnNevMesh && NavMesh.SamplePosition(position + new Vector3(-extents.x, 0, extents.z), out NavMeshHit _, navMeshTolerance, queryFilter);

        isOnNevMesh = isOnNevMesh && NavMesh.SamplePosition(position + new Vector3(-extents.x, 0, -extents.z), out NavMeshHit _, navMeshTolerance, queryFilter);
        return isOnNevMesh;
    }

    public enum OverlapStyle
    {
        SPHERE,
        BOX
    }
}
