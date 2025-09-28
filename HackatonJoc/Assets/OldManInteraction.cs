using UnityEngine;

public class OldManInteraction : MonoBehaviour
{
    [Header("References")]
    public GameObject dialoguePanel;  // Dialogue text UI
    public GameObject shopPanel;      // Shop menu UI
    public string dialogueText = "Welcome, traveler! Press E to trade.";

    [Header("Settings")]
    public KeyCode interactKey = KeyCode.E;

    private bool playerInRange = false;
    private bool dialogueShown = false;
    private bool shopOpen = false;

    private void Start()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    private void Update()
    {
        if (!playerInRange) return;

        // If in range and dialogue is showing
        if (dialogueShown && !shopOpen && Input.GetKeyDown(interactKey))
        {
            OpenShop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (!dialogueShown)
                ShowDialogue();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (dialogueShown)
                HideDialogue();

            if (shopOpen)
                CloseShop();
        }
    }

    private void ShowDialogue()
    {
        dialogueShown = true;
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);

            // If you have a text component, set it here
            var txt = dialoguePanel.GetComponentInChildren<UnityEngine.UI.Text>();
            if (txt != null) txt.text = dialogueText;
        }
    }

    private void HideDialogue()
    {
        dialogueShown = false;
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void OpenShop()
    {
        shopOpen = true;
        if (shopPanel != null)
            shopPanel.SetActive(true);
    }

    private void CloseShop()
    {
        shopOpen = false;
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }
}
