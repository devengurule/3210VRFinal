using System;
using TMPro;
using UnityEngine;

public class CountingScanned : MonoBehaviour, I_ScanObject, I_Items
{
    public static event Action<int> CustomerOrderCompleted;

    private int currentValue = 0;
    private int totalValue = 0;
    private string currentName;

    [Header("Check Out Order")]
    [SerializeField] private GameObject CheckOutUI;
    [SerializeField] private TMP_Text ItemNameText;
    [SerializeField] private TMP_Text ItemPriceText;
    [SerializeField] private TMP_Text TotalOrderCostText;


    void Start()
    {
        currentValue = 0;
        totalValue = 0;
        currentName = "Completed!";

        ItemNameText.text = currentName;
        ItemPriceText.text = currentValue.ToString() + " Zb";
        TotalOrderCostText.text = totalValue.ToString() + " Zb";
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

        ItemNameText.text = currentName;
        ItemPriceText.text = currentValue.ToString() + " Zb";
        TotalOrderCostText.text = totalValue.ToString() + " Zb";
    }

    public void SendingSpawnedValues(int iP, string iN)
    {

    }

    public void OrderCompleted()
    {
        CustomerOrderCompleted?.Invoke(totalValue);

        currentValue = 0;
        totalValue = 0;
        currentName = "Completed!";

        ItemNameText.text = currentName;
        ItemPriceText.text = currentValue.ToString() + " Zb";

        // This finds all objects that use the scan interface.
        MonoBehaviour[] allScripts = FindObjectsByType<ItemType>();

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
        currentValue = 0;
        totalValue = 0;
        currentName = iAmount > 1 ? "Scan Items" : "Scan Item";

        ItemNameText.text = currentName;
        ItemPriceText.text = currentValue.ToString() + " Zb";
        TotalOrderCostText.text = totalValue.ToString() + " Zb";
    }

    public void AllItemsScanned()
    {
        OrderCompleted();
    }

    public void CustomerExited()
    {
        //OrderCompleted();
    }
}