using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Stock : MonoBehaviour
{
    public static event Action<GameObject> OnStockReleased;
    private XRGrabInteractable xrGrab;

    private void Awake()
    {
        xrGrab = GetComponent<XRGrabInteractable>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("StockCollider")) return;

        if (!xrGrab.isSelected)
        {
            OnStockReleased?.Invoke(other.gameObject);

            Destroy(gameObject);
        }
    }
}
