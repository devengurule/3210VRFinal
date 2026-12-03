using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CountingScanned : MonoBehaviour, I_ScanObject, I_Items
{
    int currentValue = 0;
    int totalValue = 0;
    string currentName;

    TextMeshPro textObject;

    void Start()
    {
        // This gets the text component.
        textObject = GetComponent<TextMeshPro>();

      
    }

    public void ObjectScanned()
    {
        currentValue = 0;
    }

    // This is updating the scanned values and displays the total.
    public void SendingScannedValues(int iP, string iN)
    {
        currentValue = iP;
        totalValue += iP;
        currentName = iN;

        textObject.text = currentName + ": " + currentValue + " total: " + totalValue;
    }

    public void SendingSpawnedValues(int iP, string iN, Mesh iM)
    {

    }

    public void OrderCompleted()
    {
        currentValue = 0;
        totalValue = 0;
        currentName = "";
        textObject.text = "Order Finished";

        // This finds all objects that use the scan interface.
        MonoBehaviour[] allScripts = FindObjectsOfType<ItemType>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is ItemType && allScripts[i] != this)
            {
                Destroy(allScripts[i].gameObject);
            } 
        }
    }

    // keep empty
    public void ItemsSpawned(int iAmount)
    {
        textObject.text = "";
    }

    public void AllItemsScanned()
    {
        OrderCompleted();
    }


    public void CustomerExited()
    {
        OrderCompleted();
    }

}