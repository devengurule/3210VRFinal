using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropOffItems : MonoBehaviour, I_Customer
{

    [SerializeField] private Transform spawnLocation;
    [SerializeField] private GameObject spawnItem;
    [SerializeField] private ScannableItem[] scannableItems;
    [SerializeField] private int howManyItems;
    Vector3 itemScale = new Vector3(0.1f,0.1f,0.1f);
    private List<I_Items> m_AllTrackingSpawns = new List<I_Items>();
    void Start()
    {
     
    }

    public void SpawnItem()
    {
        StartCoroutine(SpawnItemsCoroutine());
    }

    public IEnumerator SpawnItemsCoroutine()
    {
        for (int i = 0; i < howManyItems; i++)
        {
            yield return new WaitForSeconds(0.5f);
            ScannableItem currentScanItem = scannableItems[Random.Range(0, scannableItems.Length)];
            GameObject spawnedItem = Instantiate(
                spawnItem,
                spawnLocation.position,
                Quaternion.identity
            );


            
            spawnedItem.gameObject.transform.localScale = itemScale;

            I_ScanObject m_AllScanables = spawnedItem.GetComponentInChildren<I_ScanObject>();
            m_AllScanables.SendingSpawnedValues(currentScanItem.itemPrice, currentScanItem.itemName, currentScanItem.itemMesh);
        }


        // This finds all objects that use the scan interface.
        MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is I_Items && allScripts[i] != this)
                m_AllTrackingSpawns.Add(allScripts[i] as I_Items);
        }

        for (int i = 0; i < m_AllTrackingSpawns.Count; i++)
        {
            m_AllTrackingSpawns[i].ItemsSpawned(howManyItems);
        }
    }


    public void CustomerDropOff()
    {
        SpawnItem();
    }
    

    // keep empty
    public void CustomerAtShelf(E_ShelfTypes st)
    {

    }
}
