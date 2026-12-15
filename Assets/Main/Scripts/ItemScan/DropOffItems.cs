using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropOffItems : MonoBehaviour, I_Customer
{

    [SerializeField] private Transform spawnLocation;
    [SerializeField] private Transform parentTransform;
    [SerializeField] private ScannableItem[] scannableItems;
    [SerializeField] private Vector2Int itemsSpawnRange;
    private List<I_Items> m_AllTrackingSpawns = new List<I_Items>();
    void Start()
    {
     
    }

    public void SpawnItem()
    {
        StartCoroutine(SpawnItemsCoroutine(Random.Range(itemsSpawnRange.x, itemsSpawnRange.y + 1)));
    }

    public IEnumerator SpawnItemsCoroutine(int itemsToSpawn)
    {
        m_AllTrackingSpawns.Clear();

        MonoBehaviour[] allScripts =
            FindObjectsByType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is I_Items && allScripts[i] != this)
                m_AllTrackingSpawns.Add(allScripts[i] as I_Items);
        }

        for (int i = 0; i < m_AllTrackingSpawns.Count; i++)
        {
            m_AllTrackingSpawns[i].ItemsSpawned(itemsToSpawn);
        }

        for (int i = 0; i < itemsToSpawn; i++)
        {
            yield return new WaitForSeconds(0.5f);

            ScannableItem currentScanItem =
                scannableItems[Random.Range(0, scannableItems.Length)];

            GameObject spawnedItem = Instantiate(
                currentScanItem.itemPrefab,
                spawnLocation.position,
                Quaternion.identity,
                parentTransform
            );

            I_ScanObject m_AllScanables =
                spawnedItem.GetComponent<I_ScanObject>();

            m_AllScanables.SendingSpawnedValues(
                currentScanItem.itemPrice,
                currentScanItem.itemName
            );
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
