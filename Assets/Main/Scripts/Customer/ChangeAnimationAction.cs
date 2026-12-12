
using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "CustomerAnimationChange",
    story: "Customer Animation to [currentAnim]",
    category: "Action",
    id: "ChangeAnimation"
)]
public partial class ChangeAnimationAction : Unity.Behavior.Action
{
    private string animationName;

    [SerializeReference]
    public BlackboardVariable<E_AnimationType> currentAnim;

    private List<I_Animation> m_AllCustomerTracking = new List<I_Animation>();


    protected override Status OnStart()
    {

        switch (currentAnim.Value)
        {
            case E_AnimationType.Idle:

            animationName = "Idle";
                break;

            case E_AnimationType.Walk:

                animationName = "Walking";
                break;

        }

        Debug.Log(animationName);


        MonoBehaviour[] allScripts = UnityEngine.Object.FindObjectsByType<MonoBehaviour>();

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i] is I_Animation)
                m_AllCustomerTracking.Add(allScripts[i] as I_Animation);
        }

        for (int i = 0; i < m_AllCustomerTracking.Count; i++)
        {
            m_AllCustomerTracking[i].CustomerChangeanim(animationName);
        }

        return Status.Success;
    }
}
