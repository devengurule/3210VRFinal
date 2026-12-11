using UnityEngine;
using UnityEngine.Events;

public class StockCollider : MonoBehaviour
{
    [SerializeField] private UnityEvent OnStockEnter;
    [SerializeField] private UnityEvent OnStockExit;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Stock"))
        {
            OnStockEnter?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Stock"))
        {
            OnStockExit?.Invoke();
        }
    }
}
