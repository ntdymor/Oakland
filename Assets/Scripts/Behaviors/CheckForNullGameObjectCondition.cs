using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckForNullGameObject", story: "check if [GameObject] is null", category: "Conditions", id: "6f593c7d7e3456d966c99c32498ebe8e")]
public partial class CheckForNullGameObjectCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> GameObject;

    public override bool IsTrue()
    {
        return true;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
