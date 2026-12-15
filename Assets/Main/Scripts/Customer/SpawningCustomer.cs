using UnityEngine;

public class SpawningCustomer : MonoBehaviour, I_Items
{
    [SerializeField] private Transform spawnLocation;
    [SerializeField] private GameObject spawnCustomer;

    private bool canSpawnNPC;

    private void OnEnable()
    {
        canSpawnNPC = true;
        DayManager.AnnounceShiftStart += SpawnCustomer;
        DayManager.AnnounceShiftEnd += StopSpawningCustomer;

    }

    private void OnDisable()
    {
        DayManager.AnnounceShiftStart -= SpawnCustomer;
        DayManager.AnnounceShiftEnd -= StopSpawningCustomer;
    }

    private void StopSpawningCustomer()
    {
        canSpawnNPC = false;
    }

    public void SpawnCustomer()
    {
        canSpawnNPC = true;

        MonoBehaviour[] allScripts = FindObjectsByType<SettingTargetAI>();
        if (allScripts != null)
        {
            for (int i = 0; i < allScripts.Length; i++)
            {
                    Destroy(allScripts[i].gameObject);
            }
        }

        GameObject spawnedCustomer = Instantiate(
            spawnCustomer,
            spawnLocation.position,
            Quaternion.identity
        );
    }

    public void AllItemsScanned()
    {
       
    }


    // keep empty
    public void ItemsSpawned(int iAmount)
    {

    }

    public void CustomerExited()
    {
        if (canSpawnNPC) SpawnCustomer();
    }
}
