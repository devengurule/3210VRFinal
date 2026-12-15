using UnityEngine;

public class TimerUpOnboardingPopUp : BaseOnboardingPopUp
{
    private void OnEnable()
    {
        TimerScript.AnnounceTimeCompletion += ShowPopUp;
        DayManager.AnnounceShiftStart += DestroyPopUp;
    }

    private void OnDisable()
    {
        TimerScript.AnnounceTimeCompletion -= ShowPopUp;
        DayManager.AnnounceShiftStart -= DestroyPopUp;
    }
}
