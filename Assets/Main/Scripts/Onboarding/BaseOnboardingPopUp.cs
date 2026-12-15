using UnityEngine;

public class BaseOnboardingPopUp : MonoBehaviour
{
    [SerializeField] private GameObject visuals;

    protected virtual void ShowPopUp()
    {
        visuals.SetActive(true);
    }

    protected virtual void DestroyPopUp()
    {
        if (visuals.activeInHierarchy) Destroy(gameObject);
    }

    public void ForceDestroy()
    {
        DestroyPopUp();
    }
}
