using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RestockingController : MonoBehaviour
{
    private enum AisleID
    {
        a1,
        a2
    }

    private enum StockingState
    {
        s1,
        s2,
        s3,
        s4
    }

    [Header("Props")]
    [SerializeField] private List<GameObject> stockingProps;
    [SerializeField] private float spawnOffset;

    [Header("A1 Things")]
    [SerializeField] private GameObject a1Basket;
    [SerializeField] private Transform a1SpawnPos;
    [SerializeField] private List<GameObject> a1RestockedProps;


    [Header("A2 Things")]
    [SerializeField] private GameObject a2Basket;
    [SerializeField] private Transform a2SpawnPos;
    [SerializeField] private List<GameObject> a2RestockedProps;

    private AisleID currentAisleSelected;
    private TransitionController transitioner;

    private void Start()
    {
        transitioner = GameController.instance.transitionController;

        a1Basket.SetActive(false);
        a2Basket.SetActive(false);

        transitioner.FadeEnded += StartStockingSequence;
        MonitorController.OnCameraChanged += ToggleBaskets;
    }

    private void StartStockingSequence(float alphaTarget)
    {
        if (alphaTarget != 1) return;

        switch (currentAisleSelected)
        {
            case AisleID.a1:

                StartCoroutine(SpawnStockingProps(a1SpawnPos, GetStockingAmount(currentAisleSelected)));

                break;
            case AisleID.a2:

                StartCoroutine(SpawnStockingProps(a2SpawnPos, GetStockingAmount(currentAisleSelected)));

                break;
        }
    }

    private void ToggleBaskets(CameraID camID)
    {
        switch (camID)
        {
            case CameraID.a1Cam:

                currentAisleSelected = AisleID.a1;

                a1Basket.SetActive(true);
                a2Basket.SetActive(false);

                break;
            case CameraID.a2Cam:

                currentAisleSelected = AisleID.a2;

                a1Basket.SetActive(false);
                a2Basket.SetActive(true);

                break;
        }
    }

    private IEnumerator SpawnStockingProps(Transform spawnPosition, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Vector3 randomOffset = new Vector3(Random.Range(-spawnOffset, spawnOffset), 0f, Random.Range(-spawnOffset, spawnOffset));

            GameObject randomProp = stockingProps[Random.Range(0, stockingProps.Count - 1)];

            Instantiate(randomProp, spawnPosition.position + randomOffset, Quaternion.identity);

            yield return null;
        }
    }

    private int GetStockingAmount(AisleID aisle)
    {
        

        //int restockCount = 0;

        //List<GameObject> stockingGroups = null;

        //if (currentAisleSelected == AisleID.a1) stockingGroups = a1RestockedProps;
        //else if (currentAisleSelected == AisleID.a2) stockingGroups = a2RestockedProps;

        //if (stockingGroups == null) return 0;

        //foreach (GameObject stock in stockingGroups)
        //{
        //    if (stock.activeSelf == true) restockCount++;
        //    else continue;
        //}

        //return 4 - restockCount;
    }

    private void ResolveStockingState(AisleID id, StockingState state)
    {
        
    }
}
