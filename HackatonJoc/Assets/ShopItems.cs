using UnityEngine;

[CreateAssetMenu(fileName = "New Shop Item", menuName = "Shop System/Shop Item")]
public class ShopItems : ScriptableObject
{
    public string itemName;
    public int price;
    public string description;
    public Sprite icon; // Optional for future use

    public bool CanAfford(int playerGold)
    {
        return playerGold >= price;
    }
}