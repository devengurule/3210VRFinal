
using UnityEngine;

public class RevealScanner : MonoBehaviour
{
    [Header("Scanner Settings")]
    [SerializeField] private float radius = 1.5f;
    [SerializeField] private float softness = 0.25f;

    [Header("Detection Settings")]
    [SerializeField] private string hitObject;
    public Transform target;

    private bool scannerActive = false;

    [SerializeField] private LayerMask layerMask = Physics.DefaultRaycastLayers;
    public QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore;

    private Renderer activeRenderer;

    private MaterialPropertyBlock scannerBlock;

    private static readonly int scannerPositionProperty =
        Shader.PropertyToID("_ScannerPosition");

    private static readonly int radiusProperty =
        Shader.PropertyToID("_Radius");

    private static readonly int softnessProperty =
        Shader.PropertyToID("_Softness");

    private void Awake()
    {
        scannerBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (!scannerActive)
        {
            DeactivateScanner();
            return;
        }
        DetectingObject();
    }


    public void ActivateScanner()
    {
        scannerActive = true;

        MonoBehaviour[] allScripts = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i].gameObject.CompareTag("Bites"))
            {
                allScripts[i].gameObject.SetActive(true);
            }
        }
    }
    public void DeactivateScanner()
    {
        scannerActive = false;

        MonoBehaviour[] allScripts = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        for (int i = 0; i < allScripts.Length; i++)
        {
            if (allScripts[i].gameObject.CompareTag("Bites"))
            {
                allScripts[i].gameObject.SetActive(false);
            }
        }

        ClearPreviousRenderer();

    }
    private void DetectingObject()
    {

        if (target == null)
        {
            ClearPreviousRenderer();
            return;
        }

        if (Physics.Linecast(
            transform.position,
            target.position,
            out RaycastHit hit,
            layerMask,
            queryTriggerInteraction))
        {

            if (!string.IsNullOrEmpty(hitObject) &&
                  hit.collider.gameObject.tag != hitObject)
            {
                UsingScanner();
                return;
            }

            ClearPreviousRenderer();
            Renderer detectedRenderer =
                hit.collider.GetComponent<Renderer>();
            if (detectedRenderer == null)
            {
                detectedRenderer =
                    hit.collider.GetComponentInParent<Renderer>();
            }

            if (detectedRenderer == null)
            {
                ClearPreviousRenderer();
                return;
            }


            activeRenderer = detectedRenderer;
            UsingScanner();
        }
        else
        {
            
        }
    }

    private void UsingScanner()
    {
        if (activeRenderer == null)
            return;

        // this is just getting the existing property block.
        activeRenderer.GetPropertyBlock(scannerBlock);

        // this is just sending the scanner position to the shader.
        scannerBlock.SetVector(
            scannerPositionProperty,
            transform.position
        );

        // this is just sending the scanner radius.
        scannerBlock.SetFloat(
            radiusProperty,
            Mathf.Max(0f, radius)
        );

        // this is just sending transition softness.
        scannerBlock.SetFloat(
            softnessProperty,
            Mathf.Max(0.001f, softness)
        );

        // this is just applying the updated properties.
        activeRenderer.SetPropertyBlock(scannerBlock);

    }

    private void ClearPreviousRenderer()
    {
        if (activeRenderer == null)
            return;

        activeRenderer.GetPropertyBlock(scannerBlock);

        scannerBlock.SetVector(
            scannerPositionProperty,
            Vector4.zero
        );

        scannerBlock.SetFloat(radiusProperty, 0f);

        activeRenderer.SetPropertyBlock(scannerBlock);

        activeRenderer = null;
    }

    private void OnDisable()
    {
        ClearPreviousRenderer();

    }
}
