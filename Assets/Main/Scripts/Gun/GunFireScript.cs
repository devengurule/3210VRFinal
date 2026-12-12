using UnityEngine;

public class GunFireScript : MonoBehaviour
{
    [Header("Items")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private ParticleSystem fireEffect;
    [SerializeField] private AudioSource sfxSource;

    [Header("Values")]
    [SerializeField] private float bulletForce = 10;

    public void FireBullet()
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawnPoint.forward * bulletForce, ForceMode.Impulse);

        if (fireEffect != null) fireEffect.Play();

        sfxSource.PlayOneShot(GameController.instance.SFXController.GetAudioClip(SFX.gun));
    }
}
