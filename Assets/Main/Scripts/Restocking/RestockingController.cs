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

    [Header("Props")]
    [SerializeField] private Transform stockFolder;
    [SerializeField] private List<GameObject> stockingProps;
    [SerializeField] private float spawnOffset;

    [Header("A1 Things")]
    [SerializeField] AisleStockController a1Controller;
    [SerializeField] private GameObject a1Basket;
    [SerializeField] private Transform a1SpawnPos;


    [Header("A2 Things")]
    [SerializeField] AisleStockController a2Controller;
    [SerializeField] private GameObject a2Basket;
    [SerializeField] private Transform a2SpawnPos;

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

    private void OnDisable()
    {
        transitioner.FadeEnded -= StartStockingSequence;
        MonitorController.OnCameraChanged -= ToggleBaskets;
    }

    private void StartStockingSequence(float alphaTarget)
    {
        if (alphaTarget != 1) return;

        switch (currentAisleSelected)
        {
            case AisleID.a1:
                StartCoroutine(SpawnStockingProps(a1SpawnPos, a1Controller.GetMissingStockAmount()));
                break;
            case AisleID.a2:
                StartCoroutine(SpawnStockingProps(a2SpawnPos, a2Controller.GetMissingStockAmount()));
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
        foreach (Transform child in stockFolder)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < amount; i++)
        {
            Vector3 randomOffset = new Vector3(Random.Range(-spawnOffset, spawnOffset), 0f, Random.Range(-spawnOffset, spawnOffset));

            GameObject randomProp = stockingProps[Random.Range(0, stockingProps.Count - 1)];

            Instantiate(randomProp, spawnPosition.position + randomOffset, Quaternion.identity, stockFolder);

            yield return null;
        }
    }
}