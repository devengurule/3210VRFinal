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
        audioSource.PlayOneShot(GameController.instance.SFXController.GetAudioClip(SFX.checkOutBeep));

        if (target == null)
            return;

        
        if (Physics.Linecast(
            scanOrigin.position,
            target.position,
            out RaycastHit hit,
            layerMask,
            queryTriggerInteraction))
        {

            // This makes sure the hit object has the correct tag.
            if (string.IsNullOrEmpty(hitObject) ||
                hit.collider.gameObject.tag != hitObject)
                return;

            // This gets the scan interface and calls its scan method.
            I_ScanObject m_AllScanables = hit.collider.gameObject.GetComponentInChildren<I_ScanObject>();
            m_AllScanables.ObjectScanned();
        }
    }
}