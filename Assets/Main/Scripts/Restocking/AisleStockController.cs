using System;
using System.Collections.Generic;
using UnityEngine;

public class AisleStockController : MonoBehaviour
{
    public enum StockState
    {
        s0,
        s1,
        s2,
        s3,
        s4
    }
    public static event Action OnEmptyShelf;

    [SerializeField] private E_ShelfTypes shelfType;
    [SerializeField] private GameObject collider;
    [SerializeField] private StockState currentStockState;
    [SerializeField] private List<GameObject> stockGroups;

    private void OnEnable()
    {
        Stock.OnStockReleased += AddStock;
        CustomerShelfInteract.shelfVisited += RemoveStock;
    }

    private void OnDisable()
    {
        Stock.OnStockReleased -= AddStock;
        CustomerShelfInteract.shelfVisited -= RemoveStock;
    }

    private void Start()
    {
        ResolveStockState();
    }

    private void RemoveStock(E_ShelfTypes type)
    {
        if (type != shelfType) return;

        Debug.Log("Removing Stock");

        switch (currentStockState)
        {
            case StockState.s0:
                OnEmptyShelf?.Invoke();
                break;
            case StockState.s1:
                currentStockState = StockState.s0;
                break;
            case StockState.s2:
                currentStockState = StockState.s1;
                break;
            case StockState.s3:
                currentStockState = StockState.s2;
                break;
            case StockState.s4:
                currentStockState = StockState.s3;
                break;
        }

        ResolveStockState();
    }

    private void AddStock(GameObject colliderObject)
    {
        if (colliderObject != collider) return;

        switch (currentStockState)
        {
            case StockState.s0:
                currentStockState = StockState.s1;
                break;
            case StockState.s1:
                currentStockState = StockState.s2;
                break;
            case StockState.s2:
                currentStockState = StockState.s3;
                break;
            case StockState.s3:
                currentStockState = StockState.s4;
                break;
        }

        ResolveStockState();
    }

    public void ResolveStockState()
    {
        switch (currentStockState)
        {
            case StockState.s0:
                stockGroups[0].GetComponent<StockingProps>().ToggleProps();
                stockGroups[1].GetComponent<StockingProps>().Reset();
                stockGroups[2].GetComponent<StockingProps>().Reset();
                stockGroups[3].GetComponent<StockingProps>().Reset();
                break;
            case StockState.s1:
                stockGroups[0].GetComponent<StockingProps>().ToggleProps();
                stockGroups[1].GetComponent<StockingProps>().Reset();
                stockGroups[2].GetComponent<StockingProps>().Reset();
                stockGroups[3].GetComponent<StockingProps>().Reset();
                break;
            case StockState.s2:
                stockGroups[0].GetComponent<StockingProps>().ToggleProps();
                stockGroups[1].GetComponent<StockingProps>().ToggleProps();
                stockGroups[2].GetComponent<StockingProps>().Reset();
                stockGroups[3].GetComponent<StockingProps>().Reset();
                break;
            case StockState.s3:
                stockGroups[0].GetComponent<StockingProps>().ToggleProps();
                stockGroups[1].GetComponent<StockingProps>().ToggleProps();
                stockGroups[2].GetComponent<StockingProps>().ToggleProps();
                stockGroups[3].GetComponent<StockingProps>().Reset();
                break;
            case StockState.s4:
                stockGroups[0].GetComponent<StockingProps>().ToggleProps();
                stockGroups[1].GetComponent<StockingProps>().ToggleProps();
                stockGroups[2].GetComponent<StockingProps>().ToggleProps();
                stockGroups[3].GetComponent<StockingProps>().ToggleProps();
                break;
        }
    }

    public int GetMissingStockAmount()
    {
        switch (currentStockState)
        {
            case StockState.s0:
                return 4;
            
            case StockState.s1:
                return 3;
            
            case StockState.s2:
                return 2;
            
            case StockState.s3:
                return 1;
            
            case StockState.s4:
                return 0;

            default:
                return 0;
        }
    }

    public void TurnOffPhantomProps()
    {
        switch (currentStockState)
        {
            case StockState.s0:

                stockGroups[0].GetComponent<StockingProps>().Reset();

                break;
            case StockState.s1:

                stockGroups[1].GetComponent<StockingProps>().Reset();

                break;
            case StockState.s2:

                stockGroups[2].GetComponent<StockingProps>().Reset();

                break;
            case StockState.s3:

                stockGroups[3].GetComponent<StockingProps>().Reset();

                break;
        }
    }

    public void ShowPhantomProps()
    {
        switch (currentStockState)
        {
            case StockState.s0:

                stockGroups[0].GetComponent<StockingProps>().TogglePhantomProps();

                break;
            case StockState.s1:

                stockGroups[1].GetComponent<StockingProps>().TogglePhantomProps();

                break;
            case StockState.s2:

                stockGroups[2].GetComponent<StockingProps>().TogglePhantomProps();

                break;
            case StockState.s3:

                stockGroups[3].GetComponent<StockingProps>().TogglePhantomProps();

                break;
        }
    }
}
