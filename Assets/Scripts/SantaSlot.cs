using System;
using UnityEngine;
using UnityEngine.UI;
public class SantaSlot : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public ItemData sellItem;
    public int sellCount;
    public int totalGold;
    private Image SantaSlotImage;
    private Image ItemImage;
    private Text CountText;
    private Text TotalText;
    private Text TotalGoldText;
    
        
    
    private void Awake()
    {
        SantaSlotImage = transform.GetChild(0).GetComponent<Image>();
        ItemImage = transform.GetChild(1).GetComponent<Image>();
        CountText = transform.GetChild(2).GetComponent<Text>();
        TotalText = transform.GetChild(3).GetComponent<Text>();
        TotalGoldText = transform.GetChild(4).GetComponent<Text>();
    }

    public void Start()
    {
        SetSlot(null);
    }

    public void OnEnable()
    {
        SetSlot(null);
    }

    public void SetSlot(ItemData item)
    {
        if (item == null)
        {
            sellItem = null;
            sellCount = 0;
            SantaSlotImage.color = Color.white;
            CountText.text = sellCount.ToString();
            ItemImage.sprite = null;
            TotalText.text = "보유 수량 : 0개";
            TotalGoldSet();
            return;
        }
        sellCount = 1;
        SantaSlotImage.color = item.GradeColor();
        CountText.text = sellCount.ToString();
        ItemImage.sprite = item.ItemSprite;
        TotalText.text = "보유 수량 : "+item.ItemCount+"개";
        TotalGoldSet();
    }

    public void TotalGoldSet()
    {
        if (sellItem == null)
        {
            totalGold = 0;
            TotalGoldText.text = totalGold.ToString();
            return;
        }
        totalGold = sellItem.ItemPrice * sellCount;
        TotalGoldText.text = totalGold.ToString();
    }
    public void ClickCubeSlot()
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        //집은 아이템이 없다면 리턴
        if (!ItemInventoryManager.instance.IsDragging()) return;
        
        if(ItemInventoryManager.instance.draggingItemSlot.item)
        {
            sellItem = ItemInventoryManager.instance.draggingItemSlot.item;
            //드래깅 아이템 끄기 
            ItemInventoryManager.instance.draggingItem.SetActive(false);
            //들고있던 아이템의 슬롯 세팅 해주기
            ItemInventoryManager.instance.draggingItemSlot.SetSlot(ItemInventoryManager.instance.draggingItemSlot.item);
            //산타슬롯 세팅
            SetSlot(sellItem);
        }
    }

    public void UpBtn(int count)
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        if(sellItem == null) return;
        if (count == 0) sellCount = sellItem.ItemCount; //all 버튼 용
        sellCount += count;
        if(sellCount > sellItem.ItemCount) sellCount = sellItem.ItemCount;
        CountText.text = sellCount.ToString();
        TotalGoldSet();
    }
    public void DownBtn(int count)
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        if(sellItem == null) return;
        if(count == 0) sellCount = 1;
        sellCount -= count;
        if(sellCount < 1) sellCount = 1;
        CountText.text = sellCount.ToString();
        TotalGoldSet();
    }

    public void SellItemBtn()
    {
        if (sellItem == null)
        {
            AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
            return;
        }

        if (sellCount == 0)
        {
            AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
            return;
        }
        //팔기
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Take);
        GameManager.instance.GetGold(totalGold); 
        sellItem.ItemCount -= sellCount;
        ItemInventoryManager.instance.InitInventory();
        sellItem = null;
        SetSlot(null);
    }
}
