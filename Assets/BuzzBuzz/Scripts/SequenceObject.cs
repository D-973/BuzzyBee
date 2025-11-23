using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SequenceObject : MonoBehaviour
{
    private SequenceManager sequenceManager;
    private bool hasBeenTouched = false;

    [Header("Visual Feedback")]
    public Material highlightMaterial;
    private Material originalMaterial;
    private Renderer objectRenderer;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
        {
            originalMaterial = objectRenderer.material;
        }
    }

    public void Initialize(SequenceManager manager)
    {
        sequenceManager = manager;
        SetupHandDetection();
    }

    void SetupHandDetection()
    {
        // Add trigger detection for hands
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if it's a hand
        if (IsHand(other) && !hasBeenTouched)
        {
            hasBeenTouched = true;
            sequenceManager.ObjectTouched(gameObject);
        }
    }

    bool IsHand(Collider other)
    {
        // Check for XR hand components or tags
        return other.CompareTag("Hand") ||
               other.GetComponent<XRDirectInteractor>() != null ||
               other.name.Contains("Hand") ||
               other.name.Contains("hand");
    }

    public void Highlight()
    {
        if (objectRenderer != null && highlightMaterial != null)
        {
            objectRenderer.material = highlightMaterial;
        }
    }

    public void RemoveHighlight()
    {
        if (objectRenderer != null && originalMaterial != null)
        {
            objectRenderer.material = originalMaterial;
        }
    }

    void OnEnable()
    {
        hasBeenTouched = false;
        RemoveHighlight();
    }
}