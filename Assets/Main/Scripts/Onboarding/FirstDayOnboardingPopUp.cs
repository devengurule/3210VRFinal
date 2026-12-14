using UnityEngine;

public class FirstDayOnboardingPopUp : BaseOnboardingPopUp
{
    private void OnEnable()
    {
        DayManager.AnnounceShiftStart += ShowPopUp;
        DayManager.AnnounceShiftEnd += DestroyPopUp;
    }

    private void OnDisable()
    {
        DayManager.AnnounceShiftStart -= ShowPopUp;
        DayManager.AnnounceShiftEnd -= DestroyPopUp;
    }
}
