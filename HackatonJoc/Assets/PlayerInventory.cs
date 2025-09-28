using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    [Header("Player Stats")]
    public int gold = 200; // Default starting gold

    [Header("Inventory")]
    public List<ShopItems> inventory = new List<ShopItems>();

    // References to other components
    private ShopSystem shopSystem;
    private PlayerStats playerStats;

    // Session-based saving (resets when game is closed)
    private static bool hasSessionData = false;
    private static int sessionGold = 200;
    private static int sessionApa = 0;
    private static int sessionMancare = 0;

    void Start()
    {
        Debug.Log("PlayerInventory: Starting...");

        // Load session data if available (from same play session)
        LoadSessionData();

        shopSystem = FindFirstObjectByType<ShopSystem>();
        playerStats = GetComponent<PlayerStats>();

        Debug.Log($"PlayerInventory: Starting with {gold} gold");
        ShowInventory();
    }

    void Update()
    {
        // Press P to give yourself test items (for testing)
        if (Input.GetKeyDown(KeyCode.P))
        {
            AddTestItems();
        }

        // Press O to show inventory
        if (Input.GetKeyDown(KeyCode.O))
        {
            ShowInventory();
        }
    }

    // Save data for current play session only (not persistent)
    public void SaveSessionData()
    {
        sessionGold = gold;
        sessionApa = GetItemCount("apa");
        sessionMancare = GetItemCount("mancare");
        hasSessionData = true;

        Debug.Log($"SAVED SESSION DATA: Gold={sessionGold}, Apa={sessionApa}, Mancare={sessionMancare}");
    }

    // Load data from current play session
    void LoadSessionData()
    {
        if (hasSessionData)
        {
            Debug.Log("Loading session data from same play session...");

            gold = sessionGold;
            inventory.Clear();

            Debug.Log($"Found session data: Gold={gold}, Apa={sessionApa}, Mancare={sessionMancare}");

            // Add apa items
            for (int i = 0; i < sessionApa; i++)
            {
                ShopItems apa = ScriptableObject.CreateInstance<ShopItems>();
                apa.itemName = "Apa";
                apa.price = 10;
                apa.description = "Refreshing water";
                inventory.Add(apa);
            }

            // Add mancare items
            for (int i = 0; i < sessionMancare; i++)
            {
                ShopItems mancare = ScriptableObject.CreateInstance<ShopItems>();
                mancare.itemName = "Mancare";
                mancare.price = 15;
                mancare.description = "Nutritious food";
                inventory.Add(mancare);
            }

            Debug.Log($"LOADED SESSION DATA: Gold={gold}, Total items={inventory.Count}");

            // Update UI if available
            if (playerStats != null)
                playerStats.UpdateInventoryCounters();
        }
        else
        {
            Debug.Log("No session data found - using default values (200 gold)");
            gold = 200; // Reset to default
            inventory.Clear();
        }
    }

    // Add test items for debugging
    void AddTestItems()
    {
        gold = 250;

        // Add 3 Apa
        for (int i = 0; i < 3; i++)
        {
            ShopItems apa = ScriptableObject.CreateInstance<ShopItems>();
            apa.itemName = "Apa";
            apa.price = 10;
            apa.description = "Refreshing water";
            inventory.Add(apa);
        }

        // Add 3 Mancare
        for (int i = 0; i < 3; i++)
        {
            ShopItems mancare = ScriptableObject.CreateInstance<ShopItems>();
            mancare.itemName = "Mancare";
            mancare.price = 15;
            mancare.description = "Nutritious food";
            inventory.Add(mancare);
        }

        Debug.Log("Added test items!");
        ShowInventory();

        // Update UI if PlayerStats exists
        if (playerStats != null)
            playerStats.UpdateInventoryCounters();
    }

    public bool CanAfford(int cost)
    {
        return gold >= cost;
    }

    public bool PurchaseItem(ShopItems item)
    {
        if (CanAfford(item.price))
        {
            gold -= item.price;
            inventory.Add(item);
            Debug.Log($"Purchased {item.itemName} for {item.price} gold. Remaining gold: {gold}");

            // Save session data after purchase
            SaveSessionData();

            // Update gold counter immediately
            if (shopSystem != null)
                shopSystem.UpdateGoldDisplay(gold);

            // Update inventory counters
            if (playerStats != null)
                playerStats.UpdateInventoryCounters();

            return true;
        }
        else
        {
            Debug.Log($"Not enough gold to buy {item.itemName}. Need {item.price}, have {gold}");
            return false;
        }
    }

    public int GetGold()
    {
        return gold;
    }

    // Method to get count of specific item type
    public int GetItemCount(string itemName)
    {
        int count = 0;
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].itemName.ToLower().Contains(itemName.ToLower()))
            {
                count++;
            }
        }
        return count;
    }

    // Method to remove item from inventory (used by PlayerStats)
    public bool RemoveItem(string itemName)
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].itemName.ToLower().Contains(itemName.ToLower()))
            {
                Debug.Log($"Removing {inventory[i].itemName} from inventory");
                inventory.RemoveAt(i);

                // Save session data after consuming
                SaveSessionData();

                // Update inventory counters after removal
                if (playerStats != null)
                    playerStats.UpdateInventoryCounters();

                return true;
            }
        }
        Debug.Log($"Could not find {itemName} in inventory to remove");
        return false;
    }

    // Debug method to show all inventory items
    public void ShowInventory()
    {
        Debug.Log($"=== INVENTORY ({inventory.Count} items) ===");
        Debug.Log($"Gold: {gold}");
        for (int i = 0; i < inventory.Count; i++)
        {
            Debug.Log($"{i + 1}. {inventory[i].itemName}");
        }
        Debug.Log($"Apa count: {GetItemCount("apa")}");
        Debug.Log($"Mancare count: {GetItemCount("mancare")}");
        Debug.Log("===============================");
    }

    // Reset session data (for testing)
    [ContextMenu("Reset Session Data")]
    public void ResetSessionData()
    {
        hasSessionData = false;
        sessionGold = 200;
        sessionApa = 0;
        sessionMancare = 0;
        gold = 200;
        inventory.Clear();
        Debug.Log("Reset session data to defaults!");

        if (playerStats != null)
            playerStats.UpdateInventoryCounters();
    }
}