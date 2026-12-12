using UnityEngine;

public class NPCFootStep : MonoBehaviour
{
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Room") return;

        audioSource.PlayOneShot(GameController.instance.SFXController.GetAudioClip(SFX.footstep));
    }
}
