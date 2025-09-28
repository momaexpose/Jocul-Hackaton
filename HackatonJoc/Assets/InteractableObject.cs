using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction Settings")]
    public KeyCode interactionKey = KeyCode.E;
    public Transform interactionTrigger; // Reference to the sphere child object

    [Header("UI References")]
    public SelectionMenu selectionMenu;
    public GameObject interactionPrompt;

    [Header("Visual Feedback")]
    public GameObject highlightEffect; // Optional: object to show when player is near

    private bool playerInRange = false;
    private bool menuCurrentlyOpen = false;
    private InteractionTrigger triggerScript;

    void Start()
    {
        // Set up the interaction trigger
        SetupInteractionTrigger();

        // Hide UI elements at start
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (highlightEffect != null)
            highlightEffect.SetActive(false);

        if (selectionMenu == null)
            selectionMenu = FindObjectOfType<SelectionMenu>();
    }

    void SetupInteractionTrigger()
    {
        // If no trigger is assigned, try to find the sphere child
        if (interactionTrigger == null)
        {
            // Look for a child named "Sphere" or any child with a sphere collider
            Transform sphereChild = transform.Find("Sphere");
            if (sphereChild == null)
            {
                // Look for any child with SphereCollider
                SphereCollider[] childColliders = GetComponentsInChildren<SphereCollider>();
                if (childColliders.Length > 0)
                {
                    sphereChild = childColliders[0].transform;
                }
            }

            if (sphereChild != null)
            {
                interactionTrigger = sphereChild;
            }
            else
            {
                Debug.LogError("No interaction trigger found! Please assign the sphere child object or ensure it exists.");
                return;
            }
        }

        // Get or add the InteractionTrigger script
        triggerScript = interactionTrigger.GetComponent<InteractionTrigger>();
        if (triggerScript == null)
        {
            triggerScript = interactionTrigger.gameObject.AddComponent<InteractionTrigger>();
        }

        // Set this object as the parent interactable
        triggerScript.parentInteractable = this;

        Debug.Log("Interaction trigger set up on " + interactionTrigger.name + " for " + gameObject.name);
    }

    void Update()
    {
        HandleInteraction();
    }

    void HandleInteraction()
    {
        if (playerInRange && Input.GetKeyDown(interactionKey) && !menuCurrentlyOpen)
        {
            OpenSelectionMenu();
        }
    }

    // Called by the InteractionTrigger script
    public void OnPlayerEnterRange()
    {
        if (!menuCurrentlyOpen)
        {
            playerInRange = true;
            ShowInteractionPrompt();
            Debug.Log("Player entered interaction range of " + gameObject.name);
        }
    }

    // Called by the InteractionTrigger script
    public void OnPlayerExitRange()
    {
        playerInRange = false;
        HideInteractionPrompt();
        Debug.Log("Player left interaction range of " + gameObject.name);
    }

    void ShowInteractionPrompt()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(true);

        if (highlightEffect != null)
            highlightEffect.SetActive(true);
    }

    void HideInteractionPrompt()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (highlightEffect != null)
            highlightEffect.SetActive(false);
    }

    void OpenSelectionMenu()
    {
        if (selectionMenu != null)
        {
            menuCurrentlyOpen = true;
            HideInteractionPrompt();
            selectionMenu.ShowMenu();

            // Subscribe to menu events if needed
            StartCoroutine(WaitForMenuClose());
        }
    }

    System.Collections.IEnumerator WaitForMenuClose()
    {
        // Wait until menu is closed
        while (selectionMenu.selectionPanel.activeInHierarchy)
        {
            yield return null;
        }

        menuCurrentlyOpen = false;

        // Show prompt again if player is still in range
        if (playerInRange)
        {
            ShowInteractionPrompt();
        }
    }

    // Optional: Visual debug for interaction range
    void OnDrawGizmosSelected()
    {
        if (interactionTrigger != null)
        {
            SphereCollider sphereCol = interactionTrigger.GetComponent<SphereCollider>();
            if (sphereCol != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.matrix = Matrix4x4.TRS(interactionTrigger.position, interactionTrigger.rotation, interactionTrigger.lossyScale);
                Gizmos.DrawWireSphere(Vector3.zero, sphereCol.radius);
            }
        }
    }
}