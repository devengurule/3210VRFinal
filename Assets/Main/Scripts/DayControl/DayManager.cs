using System;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    public static event Action AnnounceShiftStart;
    public static event Action AnnounceShiftEnd;

    private bool isMorning;
    private bool fenceStateDown;
    private bool timerStateFinished;

    private void OnEnable()
    {
        TimerScript.AnnounceTimeCompletion += UpdateTimerFinished;

        LowerFencePart.IsFenceClosed += UpdateFenceState;
    }

    private void OnDisable()
    {
        TimerScript.AnnounceTimeCompletion -= UpdateTimerFinished;

        LowerFencePart.IsFenceClosed -= UpdateFenceState;
    }

    private void Start()
    {
        isMorning = true;
        fenceStateDown = true;
        timerStateFinished = false;
        ResetToMorning();
    }

    private void UpdateFenceState(bool isDown)
    {
        fenceStateDown = isDown;
        CheckStates();
    }

    private void UpdateTimerFinished()
    {
        timerStateFinished = true;
        CheckStates();
    }

    private void CheckStates()
    {
        if (fenceStateDown && timerStateFinished && !isMorning)
        {
            ResetToMorning();
            return;
        }

        if (!fenceStateDown && isMorning)
        {
            StartDay();
            return;
        }
    }

    private void ResetToMorning()
    {
        timerStateFinished = false;
        isMorning = true;

        try
        {
            AnnounceShiftEnd.Invoke();
            Debug.Log("[DayManager] - You have officially ended the day and returned to morning");
        }
        catch (Exception) { }
    }

    private void StartDay()
    {
        isMorning = false;

        try
        {
            AnnounceShiftStart.Invoke();
            Debug.Log("[DayManager] - You have officially started the day");
        }
        catch (Exception) { }
    }
}
