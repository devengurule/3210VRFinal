
using UnityEngine;
using System.Collections.Generic;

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

    // ADDED: Bite Mark Settings
    [Header("Bite Mark Settings")]
    [SerializeField] private float biteActivateDistance = 0.01f;
    [SerializeField] private float biteDeactivateDistance = 1.38f;

    private List<GameObject> biteMarks = new List<GameObject>();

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
        DetectingObject();

        // ADDED: Update bite mark activation.
        UpdateBiteMarks();
    }

    // ADDED: Bite Mark Distance Detection
    private void UpdateBiteMarks()
    {
        if (target == null)
            return;

        // ADDED: Find all bite marks, including inactive ones.
        MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (MonoBehaviour script in allScripts)
        {
            if (script.CompareTag("Bites") &&
                !biteMarks.Contains(script.gameObject))
            {
                biteMarks.Add(script.gameObject);

                // Start with all bite marks deactivated.
                script.gameObject.SetActive(false);
            }
        }

        foreach (GameObject bite in biteMarks)
        {
            if (bite == null)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                bite.transform.position
            );

            Debug.Log(distance);

            // Activate when the scanner gets close.
            if (!bite.activeSelf && distance <= biteActivateDistance)
            {
                bite.SetActive(true);
            }

            // Deactivate when the scanner moves away.
            else if (bite.activeSelf && distance >= biteDeactivateDistance)
            {
                bite.SetActive(false);
            }
        }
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
