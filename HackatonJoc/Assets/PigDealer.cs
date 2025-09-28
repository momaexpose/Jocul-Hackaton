// PigDealer.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PigDealer : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dealPanel;
    public GameObject interactionPrompt;
    public TextMeshProUGUI dealTitle;
    public TextMeshProUGUI dealText;
    public TextMeshProUGUI instructionsText;

    [Header("Deal Settings")]
    public float healthCostPercentage = 0.5f; // 50%

    [Header("Labyrinth Instructions")]
    [TextArea(3, 10)]
    public string labyrinthInstructions = "SOLUȚIA LABIRINTULUI:\n\nStânga, Dreapta, Dreapta, Stânga.\n\nUrmează această cale exact pentru a ajunge la comoară!";

    [Header("Audio (Optional)")]
    public AudioClip dealAcceptSound;
    public AudioClip dealDeclineSound;
    public AudioClip pigOinkSound;

    private bool playerInRange = false;
    private bool dealPanelOpen = false;
    private bool dealCompleted = false;
    private PlayerInventory playerInventory;
    private AudioSource audioSource;

    void Start()
    {
        Debug.Log("PigDealer: Starting up...");

        // Ensure UI starts closed
        if (dealPanel != null)
        {
            dealPanel.SetActive(false);
            Debug.Log("Deal panel set to inactive");
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
            Debug.Log("Interaction prompt set to inactive");
        }

        // Get audio source
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Verify sphere collider exists and is trigger
        SphereCollider sphereCol = GetComponent<SphereCollider>();
        if (sphereCol != null)
        {
            if (!sphereCol.isTrigger)
            {
                Debug.LogWarning("Sphere Collider on pig is not set as trigger! Setting it now.");
                sphereCol.isTrigger = true;
            }
            Debug.Log($"Pig sphere collider found. Radius: {sphereCol.radius}");
        }
        else
        {
            Debug.LogError("No Sphere Collider found on pig! Please add one and set it as trigger.");
        }

        // Set up UI text
        UpdateDealUI();
        Debug.Log("PigDealer: Setup complete");
    }

    void Update()
    {
        // Handle interaction input - ONLY when player is in sphere collider range
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E key pressed while player in pig's sphere collider!");
            ToggleDeal();
        }

        // Handle deal acceptance
        if (dealPanelOpen && Input.GetKeyDown(KeyCode.Y))
        {
            Debug.Log("Y key pressed - accepting deal");
            AcceptDeal();
        }

        // Handle deal decline
        if (dealPanelOpen && Input.GetKeyDown(KeyCode.N))
        {
            Debug.Log("N key pressed - declining deal");
            DeclineDeal();
        }
    }

    void ToggleDeal()
    {
        dealPanelOpen = !dealPanelOpen;

        if (dealPanel != null)
        {
            dealPanel.SetActive(dealPanelOpen);
            Debug.Log($"Deal panel set to: {dealPanelOpen}");
        }

        if (dealPanelOpen)
        {
            UpdateDealUI();
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Play pig sound
            PlaySound(pigOinkSound);

            Debug.Log("Deal opened - game paused");
        }
        else
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Debug.Log("Deal closed - game resumed");
        }
    }

    void UpdateDealUI()
    {
        if (dealCompleted)
        {
            // Show instructions if deal was already completed
            if (dealTitle != null)
                dealTitle.text = "ÎNȚELEPCIUNEA PORCULUI";

            if (dealText != null)
                dealText.text = "Deja ai cunoștința, călătorule.";

            if (instructionsText != null)
            {
                instructionsText.text = labyrinthInstructions;
                instructionsText.gameObject.SetActive(true);
            }
        }
        else
        {
            // Show the deal offer
            if (dealTitle != null)
                dealTitle.text = "ACORDUL PORCULUI";

            float currentHealth = GetPlayerHealth();
            float healthCost = currentHealth * healthCostPercentage;

            if (dealText != null)
            {
                dealText.text = $"*Oink Oink* Știu drumul prin labirint...\n\n" +
                               $"Îți voi spune calea secretă, dar te va costa {healthCostPercentage * 100}% din viața ta!\n\n" +
                               $"Viața Curentă: {currentHealth:F0}\n" +
                               $"Costul Vieții: {healthCost:F0}\n" +
                               $"Rămâne: {currentHealth - healthCost:F0}\n\n" +
                               $"Apasă Y pentru a Accepta\nApasă N pentru a Refuza";
            }

            if (instructionsText != null)
            {
                instructionsText.gameObject.SetActive(false);
            }
        }
    }

    void AcceptDeal()
    {
        if (dealCompleted)
        {
            Debug.Log("Deal already completed!");
            return;
        }

        float currentHealth = GetPlayerHealth();
        float healthCost = currentHealth * healthCostPercentage;

        if (currentHealth <= healthCost)
        {
            Debug.Log("Not enough health to make deal!");
            if (dealText != null)
                dealText.text = "Nu ai suficientă viață pentru acest acord, călătorule!";
            return;
        }

        // Take health
        TakePlayerHealth(healthCost);

        // Mark deal as completed
        dealCompleted = true;

        // Play success sound
        PlaySound(dealAcceptSound);

        // Update UI to show instructions
        UpdateDealUI();

        Debug.Log($"Deal accepted! Player lost {healthCost} health and received instructions");
    }

    void DeclineDeal()
    {
        Debug.Log("Deal declined");

        // Play decline sound
        PlaySound(dealDeclineSound);

        // Close deal panel
        ToggleDeal();
    }

    float GetPlayerHealth()
    {
        // Find PlayerStats directly
        PlayerStats playerStats = FindFirstObjectByType<PlayerStats>();
        if (playerStats != null)
        {
            return playerStats.currentHealth;
        }

        Debug.LogWarning("No PlayerStats found!");
        return 100f; // Default fallback
    }

    void TakePlayerHealth(float amount)
    {
        // Find PlayerStats and take damage
        PlayerStats playerStats = FindFirstObjectByType<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.TakeDamage(amount);
            Debug.Log($"Took {amount} health via PlayerStats. Remaining: {playerStats.currentHealth}");
        }
        else
        {
            Debug.LogWarning("No PlayerStats found to take health from!");
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // SPHERE COLLIDER TRIGGER EVENTS
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Pig's sphere collider triggered by: {other.name}, Tag: {other.tag}");

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player ENTERED pig's sphere collider range!");
            playerInRange = true;
            playerInventory = other.GetComponent<PlayerInventory>();

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(true);
                Debug.Log("Pig interaction prompt activated via sphere collider");
            }
        }
        else
        {
            Debug.Log($"Non-player object entered pig sphere: {other.name}");
        }
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log($"Object exited pig's sphere collider: {other.name}");

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player LEFT pig's sphere collider range!");
            playerInRange = false;

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
                Debug.Log("Pig interaction prompt deactivated - player left sphere");
            }

            // Close deal if player moves away
            if (dealPanelOpen)
            {
                Debug.Log("Closing deal because player left sphere collider");
                ToggleDeal();
            }
        }
    }
}