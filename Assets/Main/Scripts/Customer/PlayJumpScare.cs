
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayJumpScare : MonoBehaviour
{
    [SerializeField] private GameObject attachPoint;
    [SerializeField] private Animator animator;

    private float jumpScareTimer = 0f;

    private void OnEnable()
    {
        ActivateZombie.zombieActivated += AttachtoCamera;
    }

    private void OnDisable()
    {
        ActivateZombie.zombieActivated -= AttachtoCamera;
    }

    private void AttachtoCamera()
    { 
        transform.SetParent(attachPoint.transform);


        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;


        StartCoroutine(WaitJumpScare());

    }

    IEnumerator WaitJumpScare()
    {
        yield return new WaitForSeconds(1.0f);


        animator.Play("JumpScare", 0, 0f);

        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        jumpScareTimer = info.length;

        StartCoroutine(JumpScareTimer());

        Debug.Log("activated jumpscare mode");
    }


    IEnumerator JumpScareTimer()
    {
        yield return new WaitForSeconds(jumpScareTimer);

        SceneManager.LoadScene("TestingStoreScene");
    }
}
