using UnityEngine;

public class FirstMorningOnboardingPopUp : BaseOnboardingPopUp
{
    private void Start()
    {
        ShowPopUp();
    }

    private void OnEnable()
    {
        DayManager.AnnounceShiftStart += DestroyPopUp;
    }

    private void OnDisable()
    {
        DayManager.AnnounceShiftStart -= DestroyPopUp;
    }
}
