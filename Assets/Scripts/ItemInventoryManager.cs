using System;
using UnityEngine;
using UnityEngine.UI;
public class ItemInventoryManager : MonoBehaviour
{
    public static ItemInventoryManager instance;
    public GameObject draggingItem;
    public ItemSlot draggingItemSlot;

    private void Awake()
    {
        instance = this;
    }
    
    private void Start()
    {
        draggingItem.SetActive(false);
    }
    private void FixedUpdate()
    {
        draggingItem.transform.position = Input.mousePosition;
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
            itemSlot.SetItem(draggingItem.GetComponent<Image>().sprite);
            draggingItemSlot.RemoveItem();
            draggingItem.SetActive(false);
        }
        //3.슬롯 , 노 드래깅 중
        else if (!itemSlot.IsEmpty() && !IsDragging())
        {
            Debug.Log("슬롯 , 노 드래깅중");
            draggingItemSlot = itemSlot;
            draggingItem.SetActive(true);
            draggingItem.GetComponent<Image>().sprite = itemSlot.item.GetComponent<Image>().sprite;
            
        }
        //4.슬롯 , 드래깅 중
        else if (!itemSlot.IsEmpty() && IsDragging())
        {
            Debug.Log("슬롯 , 드래깅중");
            Sprite tempSprite = itemSlot.item.GetComponent<Image>().sprite;
            itemSlot.SetItem(draggingItem.GetComponent<Image>().sprite);
            draggingItemSlot.SetItem(tempSprite);
            draggingItem.SetActive(false);
        }
        
    }
}
