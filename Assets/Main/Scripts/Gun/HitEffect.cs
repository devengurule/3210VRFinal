using UnityEngine;

public class HitEffect : MonoBehaviour
{
    private ParticleSystem ps;
    private AudioSource audioSource;

    private void Start()
    {
        ps = GetComponent<ParticleSystem>();
        audioSource = GetComponent<AudioSource>();

        audioSource.PlayOneShot(GameController.instance.SFXController.GetAudioClip(SFX.bulletImpact));
    }

    private void Update()
    {
        if (!ps.IsAlive()) Destroy(gameObject);
    }
}
