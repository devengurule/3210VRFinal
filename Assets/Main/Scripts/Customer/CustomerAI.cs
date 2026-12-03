using Unity.Behavior;
using UnityEngine;

[NodeDescription(
    name: "Drop Off",
    story: "Drops off Items customer",
    category: "Action",
    id: "DropOffAction"
)]
public class DropOffAction : Action
{
    protected override Status OnStart()
    {

        

        return Status.Success;
    }
}