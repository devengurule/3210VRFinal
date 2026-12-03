using UnityEngine;

public class BatterySlot : MonoBehaviour
{
    [SerializeField] private GameObject batteryPrefab;

    private GameObject batteryContained;
    private GameObject batteryHighlight;

    private void Start()
    {
        batteryHighlight = transform.GetChild(0).gameObject;
        batteryHighlight.SetActive(false);

        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (batteryContained != null) return;
        if (other == null) return;
        if (other.tag != "Battery") return;

        batteryHighlight.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (batteryContained != null) return;
        if (other == null) return;
        if (other.tag != "Battery") return;

        batteryHighlight.SetActive(false);
    }

    private void OnTriggerStay(Collider other)
    {
        if (batteryContained != null) return;
        if (other == null) return;
        if (other.tag != "Battery") return;
        Debug.Log(other.transform.childCount);
        if (other.transform.childCount > 3) return;

        other.transform.parent = transform;
        batteryContained = other.gameObject;
        Debug.Log("AcceptedBattery");

        batteryHighlight.SetActive(false);
    }

    private void DestroyBattery()
    {
        Destroy(batteryContained);
        batteryContained = null;
    }
}
