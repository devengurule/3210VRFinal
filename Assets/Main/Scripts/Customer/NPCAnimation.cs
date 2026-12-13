
using UnityEngine;

public class NPCAnimation : MonoBehaviour, I_Animation
{
    [SerializeField] private Animator animator;

    public void ChangeAnimation(string animationName)
    {
        animator.Play(animationName);
    }

    public void CustomerChangeanim(string anim)
    {
        ChangeAnimation(anim);
    }

    public void PlayFootstep()
    {
        // Do nothing
    }
}
