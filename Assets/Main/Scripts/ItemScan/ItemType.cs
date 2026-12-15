using System.Collections.Generic;
using UnityEngine;

public class ItemType : MonoBehaviour, I_ScanObject
{
    private string itemName;
    private int itemPrice = 0;
    private bool itemScanned = false;

    private List<I_ScanObject> m_AllScannables = new List<I_ScanObject>();

    void Start()
    {
        // This finds all objects that use the scan interface.
        MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is I_ScanObject && allScripts[i] != this)
                m_AllScannables.Add(allScripts[i] as I_ScanObject);
        }
    }

    // This sends this item's info to all registered scanners.
    public void ObjectScanned()
    {
        if (itemScanned) return;

        itemScanned = true;

        ItemManager itemManager = null;

        for (int i = 0; i < m_AllScannables.Count; i++)
        {
            if (m_AllScannables[i] is MonoBehaviour behaviour &&
                behaviour == null)
                continue;

            if (m_AllScannables[i] is ItemManager manager)
            {
                itemManager = manager;
                continue;
            }

            m_AllScannables[i].SendingScannedValues(
                itemPrice,
                itemName
            );
        }

        if (itemManager != null)
        {
            itemManager.SendingScannedValues(
                itemPrice,
                itemName
            );
        }
    }

    public void SendingScannedValues(int iP, string iN)
    {

    }

    // This updates the item's info and mesh when spawned.
    public void SendingSpawnedValues(int iP, string iN)
    {
        if (itemScanned) return;

        itemName = iN;
        itemPrice = iP;
    }
}