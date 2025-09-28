using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ShopSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject shopPanel;
    public GameObject interactionPrompt;
    public TextMeshProUGUI shopTitle;
    public TextMeshProUGUI item1Text;
    public TextMeshProUGUI item2Text;
    public TextMeshProUGUI item3Text;
    public TextMeshProUGUI lei;  // Your existing gold text element

    [Header("Shop Items")]
    public ShopItems waterItem;
    public ShopItems foodItem;
    public ShopItems treasureMapItem;

    [Header("Settings")]
    public float interactionRange = 3f;

    private bool playerInRange = false;
    private bool shopOpen = false;
    private PlayerInventory playerInventory;
    private List<ShopItems> shopItems;

    void Start()
    {
        Debug.Log("ShopSystem: Starting up...");

        // Initialize shop items list
        shopItems = new List<ShopItems> { waterItem, foodItem, treasureMapItem };

        // Ensure UI starts closed
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
            Debug.Log("Shop panel set to inactive");
        }
        else
        {
            Debug.LogError("ERROR: shopPanel not assigned!");
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
            Debug.Log("Interaction prompt set to inactive");
        }
        else
        {
            Debug.LogError("ERROR: interactionPrompt not assigned!");
        }

        // Create shop items if they don't exist
        CreateDefaultShopItems();

        UpdateShopUI();

        // Initialize gold counter display
        if (playerInventory == null)
            playerInventory = FindFirstObjectByType<PlayerInventory>();
        if (playerInventory != null)
            UpdateGoldDisplay(playerInventory.GetGold());

        Debug.Log("ShopSystem: Setup complete");
    }

    void CreateDefaultShopItems()
    {
        Debug.Log("Creating default shop items...");

        if (waterItem == null)
        {
            waterItem = ScriptableObject.CreateInstance<ShopItems>();
            waterItem.itemName = "Apa";
            waterItem.price = 10;
            waterItem.description = "Refreshing water";
            Debug.Log("Created default Apa item");
        }

        if (foodItem == null)
        {
            foodItem = ScriptableObject.CreateInstance<ShopItems>();
            foodItem.itemName = "Mancare";
            foodItem.price = 15;
            foodItem.description = "Nutritious food";
            Debug.Log("Created default Mancare item");
        }

        if (treasureMapItem == null)
        {
            treasureMapItem = ScriptableObject.CreateInstance<ShopItems>();
            treasureMapItem.itemName = "Harta";
            treasureMapItem.price = 0;
            treasureMapItem.description = "Map to hidden treasure";
            Debug.Log("Created default Harta item");
        }

        // FORCE the correct order: Apa, Mancare, Harta
        shopItems.Clear();
        shopItems.Add(waterItem);    // Index 0 = Key 1 = Apa
        shopItems.Add(foodItem);     // Index 1 = Key 2 = Mancare  
        shopItems.Add(treasureMapItem); // Index 2 = Key 3 = Harta

        Debug.Log($"FINAL SHOP ORDER:");
        Debug.Log($"Key 1 (Index 0): {shopItems[0].itemName}");
        Debug.Log($"Key 2 (Index 1): {shopItems[1].itemName}");
        Debug.Log($"Key 3 (Index 2): {shopItems[2].itemName}");
    }

    void Update()
    {
        // Handle interaction input
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E key pressed - toggling shop");
            ToggleShop();
        }

        // Handle shop item selection
        if (shopOpen)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Debug.Log("Key 1 pressed - buying item 0");
                PurchaseItem(0);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                Debug.Log("Key 2 pressed - buying item 1");
                PurchaseItem(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                Debug.Log("Key 3 pressed - buying item 2");
                PurchaseItem(2);
            }
        }
    }

    void ToggleShop()
    {
        shopOpen = !shopOpen;

        if (shopPanel != null)
        {
            shopPanel.SetActive(shopOpen);
            Debug.Log($"Shop panel set to: {shopOpen}");
        }

        if (shopOpen)
        {
            UpdateShopUI();
            // Pause game or disable player movement if desired
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Debug.Log("Shop opened - game paused");
        }
        else
        {
            // Resume game
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Debug.Log("Shop closed - game resumed");
        }
    }

    void PurchaseItem(int itemIndex)
    {
        Debug.Log($"=== PURCHASE ATTEMPT ===");
        Debug.Log($"Item Index: {itemIndex}");
        Debug.Log($"Shop Items Count: {shopItems.Count}");

        if (itemIndex >= 0 && itemIndex < shopItems.Count && playerInventory != null)
        {
            ShopItems item = shopItems[itemIndex];
            Debug.Log($"Attempting to purchase: {item.itemName} for {item.price} gold");
            Debug.Log($"Item name contains 'harta': {item.itemName.ToLower().Contains("harta")}");

            if (playerInventory.PurchaseItem(item))
            {
                UpdateShopUI(); // Refresh UI to show updated gold

                // Check if purchased item is "Harta" (treasure map)
                if (item.itemName.ToLower().Contains("harta"))
                {
                    Debug.Log("*** HARTA DETECTED! INITIATING TELEPORT! ***");
                    TeleportToJoculet();
                }
                else
                {
                    Debug.Log($"Item '{item.itemName}' does not contain 'harta' - no teleport");
                }

                Debug.Log("Purchase successful!");
            }
            else
            {
                Debug.Log("Purchase failed - not enough gold");
            }
        }
        else
        {
            Debug.LogWarning($"Invalid purchase attempt: itemIndex={itemIndex}, shopItems.Count={shopItems.Count}, playerInventory={(playerInventory != null ? "OK" : "NULL")}");
        }
    }

    void UpdateShopUI()
    {
        if (playerInventory != null)
        {
            int playerGold = playerInventory.GetGold();

            // Update item text with affordability
            UpdateItemText(item1Text, shopItems[0], playerGold, "1");
            UpdateItemText(item2Text, shopItems[1], playerGold, "2");
            UpdateItemText(item3Text, shopItems[2], playerGold, "3");

            if (shopTitle != null)
                shopTitle.text = $"TARABA BATRANULUI (Lei: {playerGold})";

            // Update permanent gold counter
            UpdateGoldDisplay(playerGold);
        }
        else
        {
            Debug.LogWarning("Cannot update shop UI - playerInventory is null");
        }
    }

    // Public method to update gold display
    public void UpdateGoldDisplay(int gold)
    {
        if (lei != null)
        {
            lei.text = $"{gold}";
        }
        else
        {
            Debug.LogWarning("lei text component is null!");
        }
    }

    void UpdateItemText(TextMeshProUGUI textComponent, ShopItems item, int playerGold, string keyNumber)
    {
        if (textComponent != null && item != null)
        {
            bool canAfford = item.CanAfford(playerGold);
            string colorTag = canAfford ? "<color=white>" : "<color=red>";
            textComponent.text = $"{colorTag}{keyNumber}. {item.itemName} - {item.price} Lei</color>";
        }
    }

    // NEW: Method to teleport to Joculet scene
    void TeleportToJoculet()
    {
        Debug.Log("=== TELEPORTING TO JOCULET ===");

        // Save player data before teleporting
        if (playerInventory != null)
        {
            Debug.Log($"Saving before teleport: Gold={playerInventory.GetGold()}, Apa={playerInventory.GetItemCount("apa")}, Mancare={playerInventory.GetItemCount("mancare")}");
            playerInventory.SaveSessionData(); // Use session-based saving
            Debug.Log("Player session data saved successfully");
        }
        else
        {
            Debug.LogError("ERROR: No playerInventory to save!");
        }

        // Resume time immediately before scene change
        Time.timeScale = 1f;
        Debug.Log("Time scale reset to 1");

        // Try to load the scene immediately
        try
        {
            Debug.Log("Attempting to load Joculet scene...");
            SceneManager.LoadScene("Joculet");
            Debug.Log("SceneManager.LoadScene called successfully");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load Joculet scene: {e.Message}");

            // Try alternative scene names
            Debug.Log("Trying alternative scene names...");
            try
            {
                SceneManager.LoadScene("joculet");
                Debug.Log("Loaded with lowercase 'joculet'");
            }
            catch
            {
                try
                {
                    SceneManager.LoadScene(1); // Try by build index
                    Debug.Log("Loaded by build index 1");
                }
                catch
                {
                    Debug.LogError("All scene loading attempts failed! Check Build Settings.");
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Shop trigger entered by: {other.name}, Tag: {other.tag}");

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected in shop area!");
            playerInRange = true;
            playerInventory = other.GetComponent<PlayerInventory>();

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(true);
                Debug.Log("Shop interaction prompt activated");
            }

            if (playerInventory == null)
            {
                Debug.LogWarning("Player doesn't have PlayerInventory component!");
            }
            else
            {
                Debug.Log("PlayerInventory connected to shop");
                // Update gold display when player enters range
                UpdateGoldDisplay(playerInventory.GetGold());
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player left shop area");
            playerInRange = false;

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
                Debug.Log("Shop interaction prompt deactivated");
            }

            // Close shop if player moves away
            if (shopOpen)
            {
                Debug.Log("Closing shop because player left area");
                ToggleShop();
            }
        }
    }

    // Debug method you can call from inspector
    [ContextMenu("Test Shop References")]
    void TestShopReferences()
    {
        Debug.Log("=== SHOP REFERENCE TEST ===");
        Debug.Log($"shopPanel: {(shopPanel != null ? "OK" : "NULL")}");
        Debug.Log($"interactionPrompt: {(interactionPrompt != null ? "OK" : "NULL")}");
        Debug.Log($"shopTitle: {(shopTitle != null ? "OK" : "NULL")}");
        Debug.Log($"item1Text: {(item1Text != null ? "OK" : "NULL")}");
        Debug.Log($"item2Text: {(item2Text != null ? "OK" : "NULL")}");
        Debug.Log($"item3Text: {(item3Text != null ? "OK" : "NULL")}");
        Debug.Log($"lei: {(lei != null ? "OK" : "NULL")}");
        Debug.Log("=========================");
    }
}