using System;
using UnityEngine;
using UnityEngine.UI;
public class ItemSlot : MonoBehaviour
{
    public ItemData item;
    public Image itemSlotImage;
    public Image itemImage;
    public Text itemCount;
    private ItemInventoryManager im;


    private void Awake()
    {
        itemSlotImage = transform.GetChild(0).GetComponent<Image>();
        itemImage = transform.GetChild(1).GetComponent<Image>();
        itemCount = transform.GetChild(2).GetComponent<Text>();
        itemCount.text = "";
    }

    private void Start()
    {
        im = ItemInventoryManager.instance;
    }

    public void SetSlot(ItemData item)
    {
        this.item = item;
        if(item == null || item.ItemCount == 0)
        {
            RemoveItem();
            return;
        }
        itemSlotImage.color = item.GradeColor();
        itemCount.text = item.ItemCount.ToString();
        itemImage.sprite = item.ItemSprite;
        
        item.itemSlot = GetComponent<ItemSlot>();
    }
    
    public void SetFairySlot(ItemData item, int count)
    {
        this.item = item;
        itemSlotImage.color = item.GradeColor();
        itemCount.text = count.ToString();
        itemImage.sprite = item.ItemSprite;
    }
    

    public bool IsEmpty()
    {
        return item == null;
    }
    //아이템 클릭
    public void ClickItemSlot()
    {
        im.ClickItem(this);
        
    }

    public void EnterItemSlot()
    {
        if (item == null)
            return;
        im.OnItemDetail(item, this);
    }
    
    public void ExitItemSlot()
    {
        im.OffItemDetail();
    }
    
    
    public void RemoveItem()
    {
        //item.itemSlot = null;
        item = null;
        itemImage.sprite = null;
        itemCount.text = "";
        
    }
}
