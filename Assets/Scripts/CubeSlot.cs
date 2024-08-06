using UnityEngine;
using UnityEngine.UI;
public class CubeSlot : MonoBehaviour
{
    [Header("Piece Item")]
    public ItemData item;
    private Image cubeSlotImage;
    private Image ItemImage;
    private Text PieceCountText;
        
    
    private void Awake()
    {
        cubeSlotImage = transform.GetChild(0).GetComponent<Image>();
        ItemImage = transform.GetChild(1).GetComponent<Image>();
        PieceCountText = transform.GetChild(2).GetComponent<Text>();
        
    }
    public void SetSlot(ItemData item)
    {
        float fillAmount = (float)item.currentPieceCount / item.requiredPieceCount;
        this.item = item;
        cubeSlotImage.color = item.GradeColor()*new Color(0.5f,0.5f,0.5f,1f);
        ItemImage.sprite = item.ItemSprite;
        ItemImage.color = Color.white * new Color(fillAmount, fillAmount, fillAmount, 1);
        PieceCountText.text = item.currentPieceCount + " / " + item.requiredPieceCount;
        if(item.currentPieceCount >= item.requiredPieceCount)
        {
            cubeSlotImage.color = item.GradeColor();
            PieceCountText.text = "complete";
        }
    }
    
    public void ClickCubeSlot()
    {
        //집은 아이템이 없다면 리턴
        if (!ItemInventoryManager.instance.IsDragging() || item.currentPieceCount >= item.requiredPieceCount) return;
        
        if(ItemInventoryManager.instance.draggingItemSlot.item == item)
        {
            //드래깅 아이템 끄기 
            ItemInventoryManager.instance.draggingItem.SetActive(false);
            //카운트 하나 감소 
            ItemInventoryManager.instance.draggingItemSlot.item.ItemCount--;
            //들고있던 아이템의 슬롯 set 해주기
            ItemInventoryManager.instance.draggingItemSlot.SetSlot(ItemInventoryManager.instance.draggingItemSlot.item);
            //현재 아이템 카운트 증가
            item.currentPieceCount++;
            SetSlot(item);
            
            
        }
    }
}
