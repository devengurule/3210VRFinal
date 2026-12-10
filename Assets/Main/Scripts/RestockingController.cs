using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RestockingController : MonoBehaviour
{
    private enum StockingProgress
    {
        group1,
        group2,
        group3,
        group4
    }

    [Header("Props")]
    [SerializeField] private List<GameObject> stockingProps;
    [SerializeField] private float spawnOffset;

    [Header("A1 Things")]
    [SerializeField] private GameObject a1Basket;
    [SerializeField] private Transform a1SpawnPos;
    [SerializeField] private Dictionary<StockingProgress, GameObject> a1RestockedProps;


    [Header("A2 Things")]
    [SerializeField] private GameObject a2Basket;
    [SerializeField] private Transform a2SpawnPos;
    [SerializeField] private Dictionary<StockingProgress, GameObject> a2RestockedProps;

    private CameraID currentAisleSelected;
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

        if (currentAisleSelected == CameraID.batteryCam || currentAisleSelected == CameraID.registerCam) return;



    }

    private void ToggleBaskets(CameraID camID)
    {
        currentAisleSelected = camID;

        switch (camID)
        {
            case CameraID.a1Cam:

                a1Basket.SetActive(true);
                a2Basket.SetActive(false);

                break;
            case CameraID.a2Cam:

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
}
