using System;
using System.Collections;
using System.Reflection.Metadata.Ecma335;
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

    private bool customerisZombie = false;
    private bool zombietransformed = false;
    private bool zombietimerstartedonce = false;
    private bool fenceOpened = false;
    private void OnEnable()
    {
        LowerFencePart.IsFenceClosed += FenceClosed;
    }

    private void OnDisable()
    {
        LowerFencePart.IsFenceClosed -= FenceClosed;
    }

    private void OnDestroy()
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
        zombietimerstartedonce = true;
        float zduration = zombieDuration;
        float time = 0;

        while (time < zduration)
        {
            time += Time.deltaTime;
            //Debug.Log("duration"+ zduration + "timeleft" + time);
            yield return null;
        }

        zombieChange.SetActive(true);

        for (int i = 0; i < humanChange.Length; i++)
        {
            humanChange[i].SetActive(false);
        }


        zombiekilltimerRoutine = StartCoroutine(ZombieKillTimer());
       // Debug.Log("activated zombie mode");
    }


    IEnumerator ZombieKillTimer()
    {
        zombietransformed = true;
        float zduration = zombieDeathTimer;
        float time = 0;

        while (time < zduration)
        {
            time += Time.deltaTime;
            //Debug.Log("duration" + zduration + "timeleft" + time);
            yield return null;
        }

        zombieActivated?.Invoke();
    }

    public void ItemsSpawned(int iAmount)
    {
        Debug.Log("customer zombie:" + customerisZombie);
        if (!customerisZombie) return;
       
        zombietimerRoutine = StartCoroutine(ZombieTransformTimer());
    }



    private void FenceClosed(bool closed)
    {
        if (!customerisZombie) return;

        if ((closed) && (!fenceOpened))
        {
            fenceOpened = true; 
            Debug.Log("stop couritine");
            StopCoroutine(zombietimerRoutine);
            StopCoroutine(zombiekilltimerRoutine);
        }
            if (zombietransformed && fenceOpened)
            {
                fenceOpened = false; 
                zombiekilltimerRoutine = StartCoroutine(ZombieKillTimer());
                return;
            }
            else
            {
                if (!zombietimerstartedonce && fenceOpened) return;
                fenceOpened = false;
                zombietimerRoutine = StartCoroutine(ZombieTransformTimer());
            }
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
