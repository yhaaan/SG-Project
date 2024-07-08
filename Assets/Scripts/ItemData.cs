using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public enum ItemGrades
    {
        Normal,
        Rare,
        Epic,
        Unique,
        Legendary
    }
    public int ItemID;
    public Sprite ItemSprite;
    public string ItemName;
    public string ItemDescription;
    public int ItemPrice;
    public int ItemCount;
    public ItemGrades ItemGrade;
    public ItemSlot itemSlot;
}
