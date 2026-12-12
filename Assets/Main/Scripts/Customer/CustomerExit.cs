using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable]
[NodeDescription(
    name: "Customer Exit",
    story: "Customer Exit",
    category: "Action",
    id: "CustomerExitAction"
)]
public class CustomerExitAction : Unity.Behavior.Action
{
    private List<I_Items> m_AllCustomerTracking = new List<I_Items>();
    protected override Status OnStart()
    {
        // This finds all objects that use the scan interface.
        MonoBehaviour[] allScripts = UnityEngine.Object.FindObjectsByType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is I_Items)
                m_AllCustomerTracking.Add(allScripts[i] as I_Items);
        }

        for (int i = 0; i < m_AllCustomerTracking.Count; i++)
        {
            m_AllCustomerTracking[i].CustomerExited();
        }

        return Status.Success;
    }
}