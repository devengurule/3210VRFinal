
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    private bool fenceClosed = false;
    private bool activatedClosed = false;

    private float zombieTime;
    private float zombieKillTime;

    private List<I_Items> m_AllTrackingSpawns = new List<I_Items>();

    private void OnEnable()
    {
        LowerFencePart.IsFenceClosed += FenceClosed;
    }

    private void OnDisable()
    {
        LowerFencePart.IsFenceClosed -= FenceClosed;
    }

    private void Start()
    {
        if (UnityEngine.Random.value < zombieChance / 100)
        {
            customerisZombie = true;
            zombieMarker.enabled = true;
        }

        Debug.Log(customerisZombie);
    }

    public void ItemsSpawned(int iAmount)
    {
        if (!customerisZombie || zombietimerstartedonce) return;

        zombietimerstartedonce = true;
        ResumeZombieTimer();
    }

    private void FenceClosed(bool closed)
    {
        // Reset when the fence opens.
        if (!closed)
        {
            fenceClosed = false;
            activatedClosed = false;
            return;
        }

        // Only run once while the fence is closed.
        if (activatedClosed) return;

        fenceClosed = true;
        activatedClosed = true;

        if (!customerisZombie)
        {
            MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>();

            m_AllTrackingSpawns.Clear();

            for (int i = 0; i < allScripts.Length; i++)
            {
                if (allScripts[i] is I_Items && allScripts[i] != this)
                {
                    m_AllTrackingSpawns.Add(allScripts[i] as I_Items);
                }
            }

            for (int i = 0; i < m_AllTrackingSpawns.Count; i++)
            {
                m_AllTrackingSpawns[i].AllItemsScanned();
            }

            return;
        }

        if (customerisZombie)
        {
            StopZombieTimers();

            zombieChange.SetActive(false);

            for (int i = 0; i < humanChange.Length; i++)
            {
                humanChange[i].SetActive(true);
            }

            MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>();

            m_AllTrackingSpawns.Clear();

            for (int i = 0; i < allScripts.Length; i++)
            {
                if (allScripts[i] is I_Items && allScripts[i] != this)
                {
                    m_AllTrackingSpawns.Add(allScripts[i] as I_Items);
                }
            }

            for (int i = 0; i < m_AllTrackingSpawns.Count; i++)
            {
                m_AllTrackingSpawns[i].AllItemsScanned();
            }
        }
    }

    private void StopZombieTimers()
    {
        if (zombietimerRoutine != null)
        {
            StopCoroutine(zombietimerRoutine);
            zombietimerRoutine = null;
        }

        if (zombiekilltimerRoutine != null)
        {
            StopCoroutine(zombiekilltimerRoutine);
            zombiekilltimerRoutine = null;
        }
    }

    private void ResumeZombieTimer()
    {
        if (fenceClosed || zombietransformed || zombieTime >= zombieDuration)
            return;

        if (zombietimerRoutine == null)
        {
            zombietimerRoutine = StartCoroutine(ZombieTransformTimer());
        }
    }

    private void ResumeZombieKillTimer()
    {
        if (fenceClosed || !zombietransformed || zombieKillTime >= zombieDeathTimer)
            return;

        if (zombiekilltimerRoutine == null)
        {
            zombiekilltimerRoutine = StartCoroutine(ZombieKillTimer());
        }
    }

    private IEnumerator ZombieTransformTimer()
    {
        while (zombieTime < zombieDuration && !fenceClosed)
        {
            zombieTime += Time.deltaTime;

            //Debug.Log("Zombie Time: " + zombieDuration + " Time: " + zombieTime);

            yield return null;
        }

        zombietimerRoutine = null;

        if (fenceClosed) yield break;

        zombieChange.SetActive(true);

        for (int i = 0; i < humanChange.Length; i++)
        {
            humanChange[i].SetActive(false);
        }

        zombietransformed = true;

        ResumeZombieKillTimer();
    }

    private IEnumerator ZombieKillTimer()
    {
        while (zombieKillTime < zombieDeathTimer && !fenceClosed)
        {
            zombieKillTime += Time.deltaTime;

            Debug.Log("Zombie kill duration: " + zombieDeathTimer + " Time: " + zombieKillTime);

            yield return null;
        }

        zombiekilltimerRoutine = null;

        if (fenceClosed) yield break;

        zombieActivated?.Invoke();
    }

    public void AllItemsScanned()
    {

    }

    public void CustomerExited()
    {

    }
}
