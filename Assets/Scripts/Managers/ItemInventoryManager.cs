using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemInventoryManager : MonoBehaviour
{
    public static ItemInventoryManager instance;

    public GameObject inventory;
    public GameObject draggingItem; //드래그 중이어서 마우스에 따라다니는 아이템
    [HideInInspector]
    public ItemSlot draggingItemSlot;//드래그 중인 아이템이 있었던 슬롯

    public GameObject itemDetail; // :: iD
    #region itemDetailComponents
    //[SerializeField]
    private Image iD_SlotImage;
    //[SerializeField]
    private Image iD_ItemImage;
    //[SerializeField]
    private Text iD_NameText;
    //[SerializeField]
    private Text iD_GradeText;
    //[SerializeField]
    private Text iD_DescriptionText;
    //[SerializeField]
    private Text iD_PriceText;
    #endregion
    
    
    

    private void Awake()
    {
        instance = this;
    }
    
    private void Start()
    {
        draggingItem.SetActive(false);
        InitInventory();
        iD_SlotImage = itemDetail.transform.GetChild(1).GetComponent<Image>();
        iD_ItemImage = itemDetail.transform.GetChild(2).GetComponent<Image>();
        iD_NameText = itemDetail.transform.GetChild(3).GetComponent<Text>();
        iD_GradeText = itemDetail.transform.GetChild(4).GetComponent<Text>();
        iD_DescriptionText = itemDetail.transform.GetChild(5).GetComponent<Text>();
        iD_PriceText = itemDetail.transform.GetChild(6).GetComponent<Text>();
        itemDetail.SetActive(false);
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
            if (itemData.ItemCount != 0)
            {
                Debug.Log(i +"_"+itemslot.name +"_"+itemData.ItemName);
                i++;
            }
        }
        //오로라진주 오류로 인한 인벤토리 null 작업
        for(; i < inventory.transform.childCount; i++)
        {
            ItemSlot itemslot = inventory.transform.GetChild(i).GetComponent<ItemSlot>();
            itemslot.SetSlot(null);
        }
        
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
            //Debug.Log("빈슬롯 , 노 드래깅중");
        }
        //2.빈슬롯 , 드래깅 중
        else if (itemSlot.IsEmpty() && IsDragging())
        {
            //Debug.Log("빈슬롯 , 드래깅중");
            itemSlot.SetSlot(draggingItemSlot.item);
            draggingItemSlot.RemoveItem();
            draggingItem.SetActive(false);
        }
        //3.슬롯 , 노 드래깅 중
        else if (!itemSlot.IsEmpty() && !IsDragging())
        {
            //Debug.Log("슬롯 , 노 드래깅중");
            draggingItemSlot = itemSlot;
            draggingItem.SetActive(true);
            draggingItem.GetComponent<Image>().sprite = itemSlot.itemImage.sprite;
            
        }
        //4.슬롯 , 드래깅 중
        else if (!itemSlot.IsEmpty() && IsDragging())
        {
            //Debug.Log("슬롯 , 드래깅중");
            ItemData tempItemData = itemSlot.item;
            itemSlot.SetSlot(draggingItemSlot.item);
            draggingItemSlot.SetSlot(tempItemData);
            draggingItem.SetActive(false);
        }

    }
    public void ClickBackGround()
    {
        if (IsDragging())
        {
            draggingItem.SetActive(false);
        }
    }
    public void OnItemDetail(ItemData itemData , ItemSlot itemSlot)
    {
        float relativeYPosition = itemSlot.transform.position.y / Screen.height;
        itemDetail.SetActive(true);
        itemDetail.transform.position = itemSlot.transform.position + new Vector3(0,Screen.height*0.2f,0);
        if(relativeYPosition > 0.5f) itemDetail.transform.position = itemSlot.transform.position + new Vector3(0,-Screen.height*0.2f,0);
        /*
        if(itemSlot.transform.position.x > 1000) itemDetail.transform.position = itemSlot.transform.position + new Vector3(-300,100,0);
        else itemDetail.transform.position = itemSlot.transform.position + new Vector3(300,100,0);
        */
        iD_SlotImage.color = itemData.GradeColor();
        iD_ItemImage.sprite = itemData.ItemSprite;
        iD_NameText.text = itemData.ItemName;
        iD_GradeText.text = "- "+itemData.ItemGrade+" -";
        iD_GradeText.color = itemData.GradeColor();
        iD_DescriptionText.text = itemData.ItemDescription;
        iD_PriceText.text = itemData.ItemPrice + "G";
    }
    public void OffItemDetail()
    {
        itemDetail.SetActive(false);
    }
}
