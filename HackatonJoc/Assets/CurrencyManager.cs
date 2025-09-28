using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class ShopItem
{
    public string itemName;
    public int price;
    public bool isPurchased;

    public ShopItem(string name, int cost)
    {
        itemName = name;
        price = cost;
        isPurchased = false;
    }
}

public class CurrencyManager : MonoBehaviour
{
    [Header("Currency Settings")]
    [SerializeField] private int startingLei = 250;
    [SerializeField] private int currentLei;

    [Header("Shop Items")]
    [SerializeField] private ShopItem water;
    [SerializeField] private ShopItem food;
    [SerializeField] private ShopItem map;

    [Header("Scene Management")]
    [SerializeField] private string missionSceneName = "Missiune";

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;

    // Events
    public static System.Action<int, int> OnLeiChanged;
    public static System.Action<int> OnLeiSpent;
    public static System.Action<string> OnItemPurchased;
    public static System.Action<string> OnInsufficientFunds;

    // Singleton pattern
    public static CurrencyManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeGame()
    {
        water = new ShopItem("Water", 10);
        food = new ShopItem("Food", 50);
        map = new ShopItem("Map", 0);

        LoadGameData();

        if (enableDebugLogs)
            Debug.Log($"Currency Manager initialized with {currentLei} lei");
    }

    public int GetLei()
    {
        return currentLei;
    }

    public void AddLei(int amount)
    {
        if (amount <= 0) return;

        int oldAmount = currentLei;
        currentLei += amount;

        if (OnLeiChanged != null)
            OnLeiChanged(oldAmount, currentLei);

        SaveGameData();

        if (enableDebugLogs)
            Debug.Log($"Added {amount} lei. Total: {currentLei} lei");
    }

    public bool SpendLei(int amount)
    {
        if (amount <= 0) return false;

        if (currentLei >= amount)
        {
            int oldAmount = currentLei;
            currentLei -= amount;

            if (OnLeiChanged != null)
                OnLeiChanged(oldAmount, currentLei);

            if (OnLeiSpent != null)
                OnLeiSpent(amount);

            SaveGameData();

            if (enableDebugLogs)
                Debug.Log($"Spent {amount} lei. Remaining: {currentLei} lei");

            return true;
        }

        return false;
    }

    public bool CanAfford(int amount)
    {
        return currentLei >= amount;
    }

    public bool PurchaseWater()
    {
        if (water.isPurchased) return false;

        if (CanAfford(water.price))
        {
            if (SpendLei(water.price))
            {
                water.isPurchased = true;

                if (OnItemPurchased != null)
                    OnItemPurchased(water.itemName);

                SaveGameData();
                return true;
            }
        }
        else
        {
            if (OnInsufficientFunds != null)
                OnInsufficientFunds(water.itemName);
        }

        return false;
    }

    public bool PurchaseFood()
    {
        if (food.isPurchased) return false;

        if (CanAfford(food.price))
        {
            if (SpendLei(food.price))
            {
                food.isPurchased = true;

                if (OnItemPurchased != null)
                    OnItemPurchased(food.itemName);

                SaveGameData();
                return true;
            }
        }
        else
        {
            if (OnInsufficientFunds != null)
                OnInsufficientFunds(food.itemName);
        }

        return false;
    }

    public bool PurchaseMap()
    {
        if (map.isPurchased) return false;

        map.isPurchased = true;

        if (OnItemPurchased != null)
            OnItemPurchased(map.itemName);

        SaveGameData();
        SceneManager.LoadScene(missionSceneName);
        return true;
    }

    public bool IsItemPurchased(string itemName)
    {
        switch (itemName.ToLower())
        {
            case "water": return water.isPurchased;
            case "food": return food.isPurchased;
            case "map": return map.isPurchased;
            default: return false;
        }
    }

    public void SaveGameData()
    {
        PlayerPrefs.SetInt("CurrentLei", currentLei);
        PlayerPrefs.SetInt("WaterPurchased", water.isPurchased ? 1 : 0);
        PlayerPrefs.SetInt("FoodPurchased", food.isPurchased ? 1 : 0);
        PlayerPrefs.SetInt("MapPurchased", map.isPurchased ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void LoadGameData()
    {
        currentLei = PlayerPrefs.GetInt("CurrentLei", startingLei);
        water.isPurchased = PlayerPrefs.GetInt("WaterPurchased", 0) == 1;
        food.isPurchased = PlayerPrefs.GetInt("FoodPurchased", 0) == 1;
        map.isPurchased = PlayerPrefs.GetInt("MapPurchased", 0) == 1;
    }

    [ContextMenu("Add 100 Lei")]
    public void AddTestLei()
    {
        AddLei(100);
    }

    [ContextMenu("Reset Game")]
    public void ResetGame()
    {
        currentLei = startingLei;
        water.isPurchased = false;
        food.isPurchased = false;
        map.isPurchased = false;
        SaveGameData();
    }
}