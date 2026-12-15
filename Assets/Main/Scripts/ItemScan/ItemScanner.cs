using UnityEngine;

public class ItemScanner : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private string hitObject;
    [SerializeField] private Transform scanOrigin;
    public Transform target;

    [SerializeField] private LayerMask layerMask = Physics.DefaultRaycastLayers;
    public QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // This checks if the target can be scanned.
    public void ScanObject()
    {
        if (target == null)
            return;

        if (Physics.Linecast(
            scanOrigin.position,
            target.position,
            out RaycastHit hit,
            layerMask,
            queryTriggerInteraction))
        {
            if (string.IsNullOrEmpty(hitObject) ||
                hit.collider.gameObject.tag != hitObject)
                return;

            I_ScanObject m_AllScanables =
                hit.collider.gameObject
                .GetComponentInChildren<I_ScanObject>();

            if (m_AllScanables == null)
                return;

            m_AllScanables.ObjectScanned();

            if (audioSource != null &&
                GameController.instance != null &&
                GameController.instance.SFXController != null)
            {
                AudioClip clip = GameController.instance
                    .SFXController.GetAudioClip(SFX.checkOutBeep);

                if (clip != null)
                    audioSource.PlayOneShot(clip);
            }
        }
    }
}