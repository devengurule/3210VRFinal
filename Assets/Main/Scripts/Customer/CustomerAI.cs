using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable]
[NodeDescription(
    name: "Drop Off",
    story: "Drops off Items customer",
    category: "Action",
    id: "DropOffAction"
)]
public class DropOffAction : Unity.Behavior.Action
{
    private List<I_Customer> m_AllCustomerTracking = new List<I_Customer>();
    protected override Status OnStart()
    {
        // This finds all objects that use the scan interface.
        MonoBehaviour[] allScripts = UnityEngine.Object.FindObjectsByType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is I_Customer)
                m_AllCustomerTracking.Add(allScripts[i] as I_Customer);
        }

        for (int i = 0; i < m_AllCustomerTracking.Count; i++)
        {
            m_AllCustomerTracking[i].CustomerDropOff();
        }

        return Status.Success;
    }
}