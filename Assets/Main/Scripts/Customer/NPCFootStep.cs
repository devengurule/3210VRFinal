using UnityEngine;

public class NPCFootstep : MonoBehaviour
{
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayFootstep()
    {
        Debug.Log("Step");
        audioSource.PlayOneShot(GameController.instance.SFXController.GetAudioClip(SFX.footstep));
    }
}
