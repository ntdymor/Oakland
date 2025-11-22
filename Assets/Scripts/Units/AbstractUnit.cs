using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(NavMeshAgent), typeof(BehaviorGraphAgent))]
public class AbstractUnit : AbstractCommandable, IMoveable
{
    private NavMeshAgent agent;
    protected BehaviorGraphAgent graphAgent;


    public float AgentRadius => agent.radius;
    

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        graphAgent = GetComponent<BehaviorGraphAgent>();
        graphAgent.SetVariableValue("Command", UnitCommands.Stop);
    }

    protected override void Start()
    {
        base.Start();
        maxHealth = unitSO.health;
        currentHealth = unitSO.health;
        Bus<UnitSpawnEvent>.Raise(new UnitSpawnEvent(this));
    }

    public void MoveTo(Vector3 position)
    {
        graphAgent.SetVariableValue("TargetLocation", position);
        graphAgent.SetVariableValue("Command", UnitCommands.Move);
    }

    public void Stop()
    {
        graphAgent.SetVariableValue("Command", UnitCommands.Stop);
    }

    private void OnDestroy()
    {
        Bus<UnitDeathEvent>.Raise(new UnitDeathEvent(this));
    }
}
