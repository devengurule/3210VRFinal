
using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "CustomerAtShelf",
    story: "At Shelf customer to [currentShelf]",
    category: "Action",
    id: "AtShelfAction"
)]
public partial class CustomerAtShelf : Unity.Behavior.Action
{
    private List<I_Customer> m_AllCustomerTracking = new List<I_Customer>();

    [SerializeReference]
    public BlackboardVariable<E_ShelfTypes> currentShelf;

    protected override Status OnStart()
    {
        MonoBehaviour[] allScripts = UnityEngine.Object.FindObjectsByType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is I_Customer)
                m_AllCustomerTracking.Add(allScripts[i] as I_Customer);
        }

        for (int i = 0; i < m_AllCustomerTracking.Count; i++)
        {
            m_AllCustomerTracking[i].CustomerAtShelf(currentShelf);
        }

        return Status.Success;
    }
}
