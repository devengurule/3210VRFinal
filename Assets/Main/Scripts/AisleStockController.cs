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

    [SerializeField] private StockState currentStockState;
    [SerializeField] private List<GameObject> stockGroups;

    private void Start()
    {
        ResolveStockState();
    }

    public void ResolveStockState()
    {
        switch (currentStockState)
        {
            case StockState.s0:
                stockGroups[0].SetActive(false);
                stockGroups[1].SetActive(false);
                stockGroups[2].SetActive(false);
                stockGroups[3].SetActive(false);
                break;
            case StockState.s1:
                stockGroups[0].SetActive(true);
                stockGroups[1].SetActive(false);
                stockGroups[2].SetActive(false);
                stockGroups[3].SetActive(false);
                break;
            case StockState.s2:
                stockGroups[0].SetActive(true);
                stockGroups[1].SetActive(true);
                stockGroups[2].SetActive(false);
                stockGroups[3].SetActive(false);
                break;
            case StockState.s3:
                stockGroups[0].SetActive(true);
                stockGroups[1].SetActive(true);
                stockGroups[2].SetActive(true);
                stockGroups[3].SetActive(false);
                break;
            case StockState.s4:
                stockGroups[0].SetActive(true);
                stockGroups[1].SetActive(true);
                stockGroups[2].SetActive(true);
                stockGroups[3].SetActive(true);
                break;
        }
    }

    public int GetMissingStockAmount()
    {
        switch (currentStockState)
        {
            case StockState.s0:
                return 0;
            
            case StockState.s1:
                return 1;
            
            case StockState.s2:
                return 2;
            
            case StockState.s3:
                return 3;
            
            case StockState.s4:
                return 4;

            default:
                return 0;
        }
    }

    public void ChangeState(StockState newState)
    {
        currentStockState = newState;
        ResolveStockState();
    }
}
