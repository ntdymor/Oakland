using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckIfGhostNull", story: "Check if [Ghost] is Null", category: "Conditions", id: "52b755dd0c7905d5674fbab4db79df35")]
public partial class CheckIfGhostNullCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Ghost;

    public override bool IsTrue()
    {
        if (Ghost.Value == null)
        {
            return true;
        }
        return false;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
