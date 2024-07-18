using UnityEngine;
using UnityEngine.UI;
public class CubeSlot : MonoBehaviour
{
    [Header("Piece Item")]
    public ItemData item;
    
    private Image cubeSlotImage;
    private Image ItemImage;
        
    
    private void Awake()
    {
        cubeSlotImage = transform.GetChild(0).GetComponent<Image>();
        ItemImage = transform.GetChild(1).GetComponent<Image>();
        InitSlot();
    }
    
    private void InitSlot()
    {
        if (!item)
            return;
        cubeSlotImage.color = item.gradeColor();
        ItemImage.sprite = item.ItemSprite;
        ItemImage.color = Color.black;
    }

    public void SetSlot(ItemData item)
    {
        this.item = item;
        cubeSlotImage.color = item.gradeColor();
        ItemImage.sprite = item.ItemSprite;
        ItemImage.color = Color.black;
        
    }
}
