using UnityEngine;

public enum ItemGrades
{
    노말,
    레어,
    에픽,
    유니크,
    레전더리
}
public enum ElementTypes
{
    Frigg,
    Nanna,
    Njord
}

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    
    public Color[] gradeColors = {Color.white, new Color(129f/255f,190f/255f,255f/255f), new Color(180f/255f,129f/255f,255f/255f), new Color(250f/255f,255f/255f,129f/255f), new Color(129f/255f,255f/255f,149f/255f)};
    
    public int ItemID;
    public Sprite ItemSprite;
    public string ItemName;
    public string ItemDescription;
    public int ItemPrice;
    public int ItemCount;
    public ItemGrades ItemGrade;
    public ElementTypes ElementType;
    public ItemSlot itemSlot;
    
    [Header("Cube")]
    public int requiredPieceCount;
    public int currentPieceCount;
    
    
    
    public Color gradeColor()
    {
        switch (ItemGrade)
        {
            case ItemGrades.노말:
                return gradeColors[0];
            case ItemGrades.레어:
                return gradeColors[1];
            case ItemGrades.에픽:
                return gradeColors[2];
            case ItemGrades.유니크:
                return gradeColors[3];
            case ItemGrades.레전더리:
                return gradeColors[4];
            default:
                return gradeColors[0];
        }
    }
}
