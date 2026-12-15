using System.Collections;
using UnityEngine;

public class DynamicSFX : MonoBehaviour
{
    [SerializeField] private SFX audioClip;
    [SerializeField] private float armLength;
    [SerializeField, Range(0f, 1f)] private float playChance;
    [SerializeField] private float playCooldown;
    private AudioSource audioSource;
    private Vector3 startingPosition;

    private void Start()
    {
        startingPosition = transform.position;

        audioSource = GetComponent<AudioSource>();

        transform.position = GetRandomPoint();

        PlayAmbience();
    }

    private void PlayAmbience()
    {
        if (Random.Range(0f, 1f) > playChance)
        {
            // Did not hit to play audio
            StartCoroutine(AudioCooldown());
        }
        else if (!audioSource.isPlaying)
        {
            // Hit to play audio

            PlayAmbientSound();
        }
    }

    private IEnumerator AudioCooldown()
    {
        float counter = 0;

        while(counter  < playCooldown)
        {
            counter += Time.deltaTime;

            yield return null;
        }

        PlayAmbience();
    }

    private void PlayAmbientSound()
    {
        transform.position = GetRandomPoint();

        audioSource.PlayOneShot(GameController.instance.SFXController.GetAudioClip(audioClip));

        StartCoroutine(AudioCooldown());
    }

    private Vector3 GetRandomPoint()
    {
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        float x = armLength * Mathf.Cos(randomAngle);
        float z = armLength * Mathf.Sin(randomAngle);

        return new Vector3(x, startingPosition.y, z);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(startingPosition, armLength);
    }
}
