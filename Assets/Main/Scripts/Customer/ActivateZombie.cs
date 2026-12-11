using System;
using System.Collections;
using UnityEngine;

public class ActivateZombie : MonoBehaviour, I_Items
{
    [SerializeField] private float zombieDuration = 60.0f;
    [SerializeField] private float zombieChance = 40.0f;
    public event Action zombieActivated;
    private Coroutine zombietimerRoutine;
    [SerializeField] private GameObject zombieChange;
    [SerializeField] private MonoBehaviour zombieMarker;
    [SerializeField] private GameObject[] humanChange;

    private bool customerisZombie;

    void Start()
    {
        if(UnityEngine.Random.value < zombieChance / 100)
        {
            customerisZombie = true;
            zombieMarker.enabled = true;
        }
        else
        {
            customerisZombie = false;
        }

        Debug.Log(customerisZombie);
    }

    IEnumerator ZombieTransformTimer()
    {
        float zduration = zombieDuration;
        float time = 0;

        while (time < zduration)
        {
            time += Time.deltaTime;
            Debug.Log("duration"+ zduration + "timeleft" + time);
            yield return null;
        }

        zombieChange.SetActive(true);

        for (int i = 0; i < humanChange.Length; i++)
        {
            humanChange[i].SetActive(false);
        }

        Debug.Log("activated zombie mode");
        zombieActivated?.Invoke();
    }

    public void ItemsSpawned(int iAmount)
    {
        if (!customerisZombie) return;
        zombietimerRoutine = StartCoroutine(ZombieTransformTimer());
    }

    // keep empty
    public void AllItemsScanned()
    {
        
    }

    // keep empty
    public void CustomerExited()
    {

    }
}
