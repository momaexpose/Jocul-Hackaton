using UnityEngine;

public class InteractionTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    public float triggerRadius = 3f;

    [Header("Debug")]
    public bool showDebugMessages = true;

    [HideInInspector]
    public InteractableObject parentInteractable;

    private SphereCollider sphereCollider;

    void Start()
    {
        SetupTriggerCollider();
    }

    void SetupTriggerCollider()
    {
        // Get or add sphere collider
        sphereCollider = GetComponent<SphereCollider>();
        if (sphereCollider == null)
        {
            sphereCollider = gameObject.AddComponent<SphereCollider>();
        }

        // Configure as trigger
        sphereCollider.isTrigger = true;
        sphereCollider.radius = triggerRadius;

        // Make sure the object has the right layer (optional)
        // gameObject.layer = LayerMask.NameToLayer("Triggers");

        if (showDebugMessages)
            Debug.Log("Interaction trigger configured on " + gameObject.name);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (showDebugMessages)
                Debug.Log("Player entered trigger: " + gameObject.name);

            if (parentInteractable != null)
            {
                parentInteractable.OnPlayerEnterRange();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (showDebugMessages)
                Debug.Log("Player exited trigger: " + gameObject.name);

            if (parentInteractable != null)
            {
                parentInteractable.OnPlayerExitRange();
            }
        }
    }

    // Update trigger radius if changed in inspector
    void OnValidate()
    {
        if (sphereCollider == null)
            sphereCollider = GetComponent<SphereCollider>();

        if (sphereCollider != null)
        {
            sphereCollider.radius = triggerRadius;
        }
    }

    // Visual debug in scene view
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, triggerRadius);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerRadius);

        // Draw a line to parent if it exists
        if (parentInteractable != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, parentInteractable.transform.position);
        }
    }
}