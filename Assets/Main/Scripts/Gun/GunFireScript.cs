using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GunFireScript : MonoBehaviour
{
    [Header("Items")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private ParticleSystem fireEffect;
    [SerializeField] private XRSocketInteractor socket;
    [SerializeField] private TextMeshProUGUI ammoDisplay;
    [SerializeField] private AudioSource audioSource;

    [Header("Values")]
    [SerializeField] private float bulletForce = 10;

    private AmmoScript currentMag = null;

    public void FireBullet()
    {
        if (currentMag == null) return;
        if (currentMag.BulletCount() == 0) return;

        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawnPoint.forward * bulletForce, ForceMode.Impulse);
        currentMag.UseBullet();
        UpdateDisplay();

        if (fireEffect != null) fireEffect.Play();

        audioSource.PlayOneShot(GameController.instance.SFXController.GetAudioClip(SFX.gun));
    }

    private void UpdateDisplay()
    {
        if (ammoDisplay == null) return;
        if (currentMag == null)
        {
            ammoDisplay.text = "0";
            return;
        }
        ammoDisplay.text = currentMag.BulletCount().ToString();
    }

    public void SocketSelect()
    {
        IXRSelectInteractable interactable = socket.GetOldestInteractableSelected();
        GameObject item = interactable.transform.gameObject;

        if (item.name.Contains("Bullet"))
        {
            if (item.TryGetComponent<BoxCollider>(out BoxCollider bx))
            {
                bx.excludeLayers = LayerMask.GetMask("I_Dynamic");
            }
            currentMag = item.GetComponent<AmmoScript>();
            UpdateDisplay();
        }
        else
        {
            socket.interactionManager.SelectExit(socket, interactable);
        }
    }

    public void SocketExit()
    {
        if (currentMag == null) return;
        if (currentMag.gameObject.TryGetComponent<BoxCollider>(out BoxCollider bx))
        {
            bx.excludeLayers = new LayerMask();
        }
        currentMag = null;
        UpdateDisplay();
    }
}
