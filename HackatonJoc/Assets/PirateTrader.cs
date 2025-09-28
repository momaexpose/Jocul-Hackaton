using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PirateTrader : MonoBehaviour
{
    [Header("UI References")]
    public GameObject offeringPanel;
    public GameObject interactionPrompt;
    public TextMeshProUGUI offeringTitle;
    public TextMeshProUGUI offeringText;
    public TextMeshProUGUI statusText;

    [Header("Trade Settings")]
    public int requiredFood = 2;
    public int requiredWater = 2;
    public float jumpBoostMultiplier = 10f; // 25% boost
    public float boostDuration = 60f; // Duration in seconds

    [Header("Audio (Optional)")]
    public AudioClip tradeSuccessSound;
    public AudioClip tradeFailSound;

    private bool playerInRange = false;
    private bool offeringOpen = false;
    private PlayerInventory playerInventory;
    private GameObject playerObject;
    private AudioSource audioSource;

    // Jump boost tracking
    private bool jumpBoostActive = false;
    private float boostEndTime;

    void Start()
    {
        Debug.Log("PirateTrader: Starting up...");

        // Ensure UI starts closed
        if (offeringPanel != null)
        {
            offeringPanel.SetActive(false);
            Debug.Log("Offering panel set to inactive");
        }
        else
        {
            Debug.LogError("ERROR: offeringPanel is not assigned in inspector!");
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
            Debug.Log("Interaction prompt set to inactive");
        }
        else
        {
            Debug.LogError("ERROR: interactionPrompt is not assigned in inspector!");
        }

        // Get audio source
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Set up UI text
        UpdateOfferingUI();
        Debug.Log("PirateTrader: Setup complete");
    }

    void Update()
    {
        // Handle interaction input
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E key pressed while player in range!");
            ToggleOffering();
        }

        // Handle trade input
        if (offeringOpen && Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("T key pressed - attempting trade");
            AttemptTrade();
        }

        // MANUAL TEST: Press U to force open the panel (for debugging)
        if (Input.GetKeyDown(KeyCode.U))
        {
            Debug.Log("=== MANUAL PANEL TEST (U key) ===");
            if (offeringPanel != null)
            {
                offeringPanel.SetActive(!offeringPanel.activeSelf);
                Debug.Log($"Manually toggled panel to: {offeringPanel.activeSelf}");
            }
            else
            {
                Debug.LogError("offeringPanel is NULL!");
            }
        }

        // MANUAL BOOST TEST: Press M to manually apply jump boost
        if (Input.GetKeyDown(KeyCode.M))
        {
            Debug.Log("=== MANUAL TRADE BOOST TEST (M key) ===");
            ApplyJumpBoost();
        }

        // SUPER SIMPLE TEST: Press Y for direct boost
        if (Input.GetKeyDown(KeyCode.Y))
        {
            Debug.Log("=== SUPER SIMPLE BOOST TEST (Y key) ===");
            BeanController bean = FindFirstObjectByType<BeanController>();
            if (bean != null)
            {
                bean.ApplyJumpBoost(2f, 10f);
                Debug.Log("Direct boost applied via FindObjectOfType!");
            }
            else
            {
                Debug.Log("No BeanController found in scene!");
            }
        }

        // Check if jump boost should end
        if (jumpBoostActive && Time.time >= boostEndTime)
        {
            EndJumpBoost();
        }
    }

    void ToggleOffering()
    {
        Debug.Log($"=== TOGGLE OFFERING CALLED ===");
        Debug.Log($"Current offeringOpen state: {offeringOpen}");
        Debug.Log($"offeringPanel null check: {(offeringPanel == null ? "NULL" : "OK")}");

        offeringOpen = !offeringOpen;

        if (offeringPanel != null)
        {
            Debug.Log($"Setting offering panel active to: {offeringOpen}");
            offeringPanel.SetActive(offeringOpen);
            Debug.Log($"Panel SetActive called. Panel should now be: {(offeringOpen ? "VISIBLE" : "HIDDEN")}");

            // Double-check if it's actually active
            Debug.Log($"Panel activeInHierarchy: {offeringPanel.activeInHierarchy}");
            Debug.Log($"Panel activeSelf: {offeringPanel.activeSelf}");
        }
        else
        {
            Debug.LogError("ERROR: offeringPanel is NULL! Check Inspector references!");
            return;
        }

        if (offeringOpen)
        {
            Debug.Log("Opening offering - updating UI and pausing game");
            UpdateOfferingUI();
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Debug.Log("Game paused, cursor unlocked, offering opened");
        }
        else
        {
            Debug.Log("Closing offering - resuming game");
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Debug.Log("Game resumed, cursor locked, offering closed");
        }

        Debug.Log("=== TOGGLE OFFERING COMPLETE ===");
    }

    void UpdateOfferingUI()
    {
        Debug.Log("Updating offering UI...");

        if (offeringTitle != null)
            offeringTitle.text = "PIRATUL ȘEF";

        if (offeringText != null)
        {
            if (jumpBoostActive)
            {
                float timeLeft = boostEndTime - Time.time;
                offeringText.text = $"Ai Cumparat Jump Boost!\nTime remaining: {timeLeft:F1}s\n";
            }
            else
            {
                offeringText.text = $"Arrr! Dă-mi niște provizii pentru un jump boost!\n\nRequired:\n• {requiredFood} Mâncare\n• {requiredWater} Apă\n\nReward: +100% Jump Power pentru 120 s\n\nApasă T ca să confirmi";
            }
        }
        else
        {
            Debug.LogWarning("offeringText is null!");
        }

        UpdateStatusText();
    }

    void UpdateStatusText()
    {
        if (statusText == null)
        {
            Debug.LogWarning("statusText is null!");
            return;
        }

        if (playerInventory == null)
        {
            statusText.text = "<color=red>Player inventory not found!</color>";
            return;
        }

        int playerFood = playerInventory.GetItemCount("mancare");
        int playerWater = playerInventory.GetItemCount("apa");

        Debug.Log($"Player has: {playerFood} mancare, {playerWater} apa");

        bool canAfford = playerFood >= requiredFood && playerWater >= requiredWater;

        if (jumpBoostActive)
        {
            statusText.text = "<color=yellow>Deja ai boost!</color>";
        }
        else if (canAfford)
        {
            statusText.text = "<color=green>Ai destule provizii!</color>";
        }
        else
        {
            statusText.text = $"<color=red>Îți trebuie: cu {Mathf.Max(0, requiredFood - playerFood)} mai multă Mancare, cu {Mathf.Max(0, requiredWater - playerWater)} mai multă apă</color>";
        }
    }

    void AttemptTrade()
    {
        Debug.Log("Attempting trade...");

        if (playerInventory == null)
        {
            Debug.LogWarning("No PlayerInventory found!");
            return;
        }

        if (jumpBoostActive)
        {
            Debug.Log("Jump boost already active!");
            PlaySound(tradeFailSound);
            return;
        }

        int playerFood = playerInventory.GetItemCount("mancare");
        int playerWater = playerInventory.GetItemCount("apa");

        Debug.Log($"Trade check: Player has {playerFood} mancare (need {requiredFood}), {playerWater} apa (need {requiredWater})");

        if (playerFood >= requiredFood && playerWater >= requiredWater)
        {
            Debug.Log("Player has enough supplies - processing trade...");

            // Remove required items
            for (int i = 0; i < requiredFood; i++)
            {
                playerInventory.RemoveItem("mancare");
            }
            for (int i = 0; i < requiredWater; i++)
            {
                playerInventory.RemoveItem("apa");
            }

            // Apply jump boost with extra debugging
            Debug.Log("About to call ApplyJumpBoost()...");
            ApplyJumpBoost();
            Debug.Log("ApplyJumpBoost() call completed");

            Debug.Log("Trade successful! Jump boost applied!");
            PlaySound(tradeSuccessSound);

            // Update UI
            UpdateOfferingUI();
        }
        else
        {
            Debug.Log("Not enough supplies for trade!");
            PlaySound(tradeFailSound);
        }
    }

    void ApplyJumpBoost()
    {
        Debug.Log("=== APPLYING JUMP BOOST ===");

        // Find player by tag
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            BeanController bean = player.GetComponent<BeanController>();
            if (bean != null)
            {
                // Apply the boost
                bean.ApplyJumpBoost(10f, 120f);

                jumpBoostActive = true;
                boostEndTime = Time.time + boostDuration;

                Debug.Log($"Jump boost applied successfully to BeanController!");
                Debug.Log($"Boost: {jumpBoostMultiplier}x for {boostDuration} seconds");
            }
            else
            {
                Debug.LogError("No BeanController found on player!");
            }
        }
        else
        {
            Debug.LogError("No player found with 'Player' tag!");
        }
    }

    void EndJumpBoost()
    {
        jumpBoostActive = false;

        // Update UI if it's open
        if (offeringOpen)
        {
            UpdateOfferingUI();
        }

        Debug.Log("Pirate trader: Jump boost tracking ended.");
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger entered by: {other.name}, Tag: {other.tag}");

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected in trigger!");
            playerInRange = true;

            // Get PlayerInventory from the player object
            playerInventory = other.GetComponent<PlayerInventory>();
            playerObject = other.gameObject;

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(true);
                Debug.Log("Interaction prompt activated");
            }
            else
            {
                Debug.LogError("ERROR: interactionPrompt is null!");
            }

            if (playerInventory == null)
            {
                Debug.LogWarning("Player doesn't have PlayerInventory component!");
            }
            else
            {
                Debug.Log("PlayerInventory found and connected!");
                // Show current inventory for debugging
                playerInventory.ShowInventory();
            }
        }
        else
        {
            Debug.Log($"Object with tag '{other.tag}' entered trigger (not Player)");
        }
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log($"Trigger exited by: {other.name}");

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player left trigger area");
            playerInRange = false;

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
                Debug.Log("Interaction prompt deactivated");
            }

            // Close offering if player moves away
            if (offeringOpen)
            {
                Debug.Log("Closing offering because player left");
                ToggleOffering();
            }
        }
    }

    // Debug method you can call from inspector or console
    [ContextMenu("Test UI References")]
    void TestUIReferences()
    {
        Debug.Log("=== UI REFERENCE TEST ===");
        Debug.Log($"offeringPanel: {(offeringPanel != null ? "OK" : "NULL")}");
        Debug.Log($"interactionPrompt: {(interactionPrompt != null ? "OK" : "NULL")}");
        Debug.Log($"offeringTitle: {(offeringTitle != null ? "OK" : "NULL")}");
        Debug.Log($"offeringText: {(offeringText != null ? "OK" : "NULL")}");
        Debug.Log($"statusText: {(statusText != null ? "OK" : "NULL")}");
        Debug.Log("========================");
    }
}