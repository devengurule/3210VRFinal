using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ActivateZombie : MonoBehaviour, I_Items
{
    [SerializeField] private float zombieDuration = 60.0f;
    [SerializeField] private float zombieChance = 40.0f;
    [SerializeField] private float zombieDeathTimer = 5.0f;
    public static event Action zombieActivated;
    private Coroutine zombietimerRoutine;
    private Coroutine zombiekilltimerRoutine;
    [SerializeField] private GameObject zombieChange;
    [SerializeField] private MonoBehaviour zombieMarker;
    [SerializeField] private GameObject[] humanChange;

    private bool customerisZombie;
    private void OnEnable()
    {
        LowerFencePart.IsFenceClosed += FenceClosed;
    }

    private void OnDisable()
    {
        LowerFencePart.IsFenceClosed -= FenceClosed;
    }

    void Start()
    {

        

        if (UnityEngine.Random.value < zombieChance / 100)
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


        zombiekilltimerRoutine = StartCoroutine(ZombieKillTimer());
        Debug.Log("activated zombie mode");
    }


    IEnumerator ZombieKillTimer()
    {
        float zduration = zombieDeathTimer;
        float time = 0;

        while (time < zduration)
        {
            time += Time.deltaTime;
            Debug.Log("duration" + zduration + "timeleft" + time);
            yield return null;
        }

        zombieActivated?.Invoke();
    }

    public void ItemsSpawned(int iAmount)
    {
        if (!customerisZombie) return;
        zombietimerRoutine = StartCoroutine(ZombieTransformTimer());
    }



    private void FenceClosed(bool closed)
    {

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
