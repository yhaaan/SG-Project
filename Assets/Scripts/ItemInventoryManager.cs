using System;
using UnityEngine;
using UnityEngine.UI;
public class ItemInventoryManager : MonoBehaviour
{
    public static ItemInventoryManager instance;

    public GameObject inventory;
    public GameObject draggingItem; //드래그 중이어서 마우스에 따라다니는 아이템
    
    private ItemSlot draggingItemSlot;//드래그 중인 아이템이 있었던 슬롯

    private void Awake()
    {
        instance = this;
    }
    
    private void Start()
    {
        draggingItem.SetActive(false);
        InitInventory();
    }
    private void FixedUpdate()
    {
        draggingItem.transform.position = Input.mousePosition;
    }

    
    public void InitInventory()
    {
        int i = 0;
        foreach (var itemData in ItemManager.instance.itemDatas)
        {
            ItemSlot itemslot = inventory.transform.GetChild(i).GetComponent<ItemSlot>();
            itemslot.SetSlot(itemData);
            i++;

        }
        ItemManager.instance.InfoInit();
        
    }
    
    public bool IsDragging()
    {
        return draggingItem.activeSelf;
    }
    public void ClickItem(ItemSlot itemSlot)
    {
        //1.빈슬롯 , 노 드래깅중
        if(itemSlot.IsEmpty() && !IsDragging())
        {
            Debug.Log("빈슬롯 , 노 드래깅중");
        }
        //2.빈슬롯 , 드래깅 중
        else if (itemSlot.IsEmpty() && IsDragging())
        {
            Debug.Log("빈슬롯 , 드래깅중");
            itemSlot.SetSlot(draggingItemSlot.item);
            draggingItemSlot.RemoveItem();
            draggingItem.SetActive(false);
        }
        //3.슬롯 , 노 드래깅 중
        else if (!itemSlot.IsEmpty() && !IsDragging())
        {
            Debug.Log("슬롯 , 노 드래깅중");
            draggingItemSlot = itemSlot;
            draggingItem.SetActive(true);
            draggingItem.GetComponent<Image>().sprite = itemSlot.itemImage.sprite;
            
        }
        //4.슬롯 , 드래깅 중
        else if (!itemSlot.IsEmpty() && IsDragging())
        {
            Debug.Log("슬롯 , 드래깅중");
            ItemData tempItemData = itemSlot.item;
            itemSlot.SetSlot(draggingItemSlot.item);
            draggingItemSlot.SetSlot(tempItemData);
            draggingItem.SetActive(false);
        }
        
    }
    
}
