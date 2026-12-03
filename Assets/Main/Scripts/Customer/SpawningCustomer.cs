using UnityEngine;

public class SpawningCustomer : MonoBehaviour, I_Items
{
    [SerializeField] private Transform spawnLocation;
    [SerializeField] private GameObject spawnCustomer;



    public void SpawnCustomer()
    {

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
        SpawnCustomer();
    }
}
