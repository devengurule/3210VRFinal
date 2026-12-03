using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "AtRegister", story: "CustomerReachesRegister", category: "Conditions", id: "e14db25dfafd7f2f6bcffe8447249ff6")]
public partial class AtRegisterCondition : Condition
{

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
