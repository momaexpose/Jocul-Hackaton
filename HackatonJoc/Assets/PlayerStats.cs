// PlayerStats.cs - Main script to manage all player statistics
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    public float healthRegenRate = 1f; // Health per second when conditions are met

    [Header("Hunger Settings")]
    public float maxHunger = 100f;
    public float currentHunger = 100f;
    public float hungerDecayRate = 2f; // Hunger lost per second
    public float hungerDamageThreshold = 20f; // Below this, player takes damage
    public float hungerDamageRate = 5f; // Damage per second when hungry

    [Header("Thirst Settings")]
    public float maxThirst = 100f;
    public float currentThirst = 100f;
    public float thirstDecayRate = 3f; // Thirst lost per second
    public float thirstDamageThreshold = 15f; // Below this, player takes damage
    public float thirstDamageRate = 7f; // Damage per second when thirsty

    [Header("UI References")]
    public UIBar healthBar;
    public UIBar hungerBar;
    public UIBar thirstBar;
    public TextMeshProUGUI apaCounter;      // Apa counter
    public TextMeshProUGUI mancareCounter;  // Mancare counter

    [Header("Consumption Settings")]
    public float foodRestoreAmount = 30f; // How much hunger food restores
    public float waterRestoreAmount = 35f; // How much thirst water restores

    // Reference to player inventory
    private PlayerInventory playerInventory;

    private void Start()
    {
        // Get reference to PlayerInventory
        playerInventory = GetComponent<PlayerInventory>();
        if (playerInventory == null)
        {
            Debug.LogWarning("PlayerStats: No PlayerInventory found on this GameObject!");
        }

        // Initialize bars
        if (healthBar != null) healthBar.SetMaxValue(maxHealth);
        if (hungerBar != null) hungerBar.SetMaxValue(maxHunger);
        if (thirstBar != null) thirstBar.SetMaxValue(maxThirst);

        UpdateAllBars();
        UpdateInventoryCounters(); // Update inventory counters

        // Start the stat decay coroutine
        StartCoroutine(StatDecayCoroutine());
    }

    private void UpdateAllBars()
    {
        if (healthBar != null) healthBar.SetValue(currentHealth);
        if (hungerBar != null) hungerBar.SetValue(currentHunger);
        if (thirstBar != null) thirstBar.SetValue(currentThirst);
    }

    // Update inventory counters
    public void UpdateInventoryCounters()
    {
        if (playerInventory == null) return;

        int apaCount = 0;
        int mancareCount = 0;

        // Count items in inventory
        for (int i = 0; i < playerInventory.inventory.Count; i++)
        {
            string itemName = playerInventory.inventory[i].itemName.ToLower();

            // Only count specific items, ignore others like "harta"
            if (itemName == "apa")
            {
                apaCount++;
            }
            else if (itemName == "mancare")
            {
                mancareCount++;
            }
            // Ignore other items like "harta" - don't count them
        }

        // Update UI
        if (apaCounter != null)
            apaCounter.text = $"Sticle Apă: {apaCount}";
        if (mancareCounter != null)
            mancareCounter.text = $"Cutii mâncare: {mancareCount}";
    }


    private IEnumerator StatDecayCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            // Decrease hunger and thirst over time
            DecreaseHunger(hungerDecayRate);
            DecreaseThirst(thirstDecayRate);

            // Check for damage from hunger/thirst
            bool shouldTakeDamage = false;
            float damageAmount = 0f;

            if (currentHunger <= hungerDamageThreshold)
            {
                shouldTakeDamage = true;
                damageAmount += hungerDamageRate;
            }

            if (currentThirst <= thirstDamageThreshold)
            {
                shouldTakeDamage = true;
                damageAmount += thirstDamageRate;
            }

            if (shouldTakeDamage)
            {
                TakeDamage(damageAmount);
            }
            else if (currentHunger > 50f && currentThirst > 50f && currentHealth < maxHealth)
            {
                // Regenerate health when well-fed and hydrated
                RestoreHealth(healthRegenRate);
            }
        }
    }

    // Health Methods
    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0f, maxHealth);
        UpdateAllBars();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void RestoreHealth(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        UpdateAllBars();
    }

    // Hunger Methods
    public void DecreaseHunger(float amount)
    {
        currentHunger = Mathf.Clamp(currentHunger - amount, 0f, maxHunger);
        UpdateAllBars();
    }

    public void RestoreHunger(float amount)
    {
        currentHunger = Mathf.Clamp(currentHunger + amount, 0f, maxHunger);
        UpdateAllBars();
    }

    // Thirst Methods
    public void DecreaseThirst(float amount)
    {
        currentThirst = Mathf.Clamp(currentThirst - amount, 0f, maxThirst);
        UpdateAllBars();
    }

    public void RestoreThirst(float amount)
    {
        currentThirst = Mathf.Clamp(currentThirst + amount, 0f, maxThirst);
        UpdateAllBars();
    }

    // Inventory-based consumption methods
    public bool ConsumeFood()
    {
        if (playerInventory == null)
        {
            Debug.Log("No PlayerInventory found!");
            return false;
        }

        // Check if we have mancare and remove it
        if (playerInventory.RemoveItem("mancare"))
        {
            // Restore hunger
            RestoreHunger(foodRestoreAmount);
            Debug.Log($"Consumed mancare! Hunger restored by {foodRestoreAmount}");
            return true;
        }
        else
        {
            Debug.Log($"No mancare in inventory! Current inventory count: {playerInventory.inventory.Count}");
            return false;
        }
    }

    public bool ConsumeWater()
    {
        if (playerInventory == null)
        {
            Debug.Log("No PlayerInventory found!");
            return false;
        }

        // Check if we have apa and remove it
        if (playerInventory.RemoveItem("apa"))
        {
            // Restore thirst
            RestoreThirst(waterRestoreAmount);
            Debug.Log($"Consumed apa! Thirst restored by {waterRestoreAmount}");
            return true;
        }
        else
        {
            Debug.Log($"No apa in inventory! Current inventory count: {playerInventory.inventory.Count}");
            return false;
        }
    }

    // Utility Methods
    public bool IsAlive()
    {
        return currentHealth > 0f;
    }

    public bool IsHungry()
    {
        return currentHunger <= hungerDamageThreshold;
    }

    public bool IsThirsty()
    {
        return currentThirst <= thirstDamageThreshold;
    }

    private void Die()
    {
        Debug.Log("Player has died! Loading Death scene...");
        Time.timeScale = 1f;
        SceneManager.LoadScene("Death");
    }

    // Updated input handling
    private void Update()
    {
        // F key - Consume food (only if you have mancare in inventory)
        if (Input.GetKeyDown(KeyCode.F))
        {
            ConsumeFood();
        }

        // G key - Consume water (only if you have apa in inventory)
        if (Input.GetKeyDown(KeyCode.G))
        {
            ConsumeWater();
        }

        // H key removed - no more manual damage dealing
    }
}