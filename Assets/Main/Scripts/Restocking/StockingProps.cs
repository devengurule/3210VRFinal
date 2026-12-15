using UnityEngine;

public class StockingProps : MonoBehaviour
{
    [SerializeField] private GameObject Props;
    [SerializeField] private GameObject PhantomProps;

    public void Reset()
    {
        Props.SetActive(false);
        PhantomProps.SetActive(false);
    }
    
    public void ToggleProps()
    {
        Props.SetActive(true);
        PhantomProps.SetActive(false);
    }

    public void TogglePhantomProps()
    {
        Props.SetActive(false);
        PhantomProps.SetActive(true);
    }
}
