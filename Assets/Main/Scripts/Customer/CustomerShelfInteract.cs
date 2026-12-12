using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerShelfInteract : MonoBehaviour, I_Customer
{
    public static event Action<E_ShelfTypes> shelfVisited;
    private List<I_Items> m_AllTrackingSpawns = new List<I_Items>();

    private void Start()
    {
        AisleStockController.OnEmptyShelf += ShelfEmpty;
    }

    private void OnDisable()
    {
        AisleStockController.OnEmptyShelf -= ShelfEmpty;
    }

    // still need to subscribe an event to this from the shelf controller when that is setup.
    public void ShelfEmpty()
    {
        m_AllTrackingSpawns.Clear();

        // This finds all objects that use the scan interface.
        MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is I_Items && allScripts[i] != this)
                m_AllTrackingSpawns.Add(allScripts[i] as I_Items);
        }

        for (int i = 0; i < m_AllTrackingSpawns.Count; i++)
        {
            m_AllTrackingSpawns[i].AllItemsScanned();
        }
    }

    public void CustomerAtShelf(E_ShelfTypes st)
    {
        Debug.Log(st);
        shelfVisited?.Invoke(st);
    }

    // keep empty
    public void CustomerDropOff()
    {
        
    }
}
