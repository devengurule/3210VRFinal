using UnityEngine;
using Unity.Behavior;
public class SettingTargetAI : MonoBehaviour, I_Items
{
    [SerializeField] private BehaviorGraphAgent agent;
    [SerializeField] private string []targetNames;
    private int amountTargets = 0;  

    private void Start()
    {
        SetTargets();
    }
    public void SetTargets()
    {

        MonoBehaviour[] allScripts = FindObjectsOfType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {

            if (allScripts[i].name == "Register Spot")
            {
                agent.BlackboardReference.SetVariableValue("RegisterTarget", allScripts[i].gameObject);
            }

            if (allScripts[i].name == "Exit Spot")
            {
                agent.BlackboardReference.SetVariableValue("ExitTarget", allScripts[i].gameObject);
            }
            if (allScripts[i].tag == "Target Spots")
            {
                Debug.Log(targetNames[amountTargets]);
                agent.BlackboardReference.SetVariableValue(targetNames[amountTargets], allScripts[i].gameObject);
                amountTargets += 1;
            }
        }



       
    }

    public void AllItemsScanned()
    {
        agent.BlackboardReference.SetVariableValue("CustomerOrderComplete", true);
    }


    // keep empty
    public void ItemsSpawned(int iAmount)
    {

    }

    public void CustomerExited()
    {

    }
}
