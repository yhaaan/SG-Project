using System;
using UnityEngine;
using UnityEngine.UI;
public class ItemSlot : MonoBehaviour
{
    public GameObject item;
    private ItemInventoryManager im;


    private void Start()
    {
        im = ItemInventoryManager.instance;
        item = transform.GetChild(1).gameObject;
        item.SetActive(false);
    }


    public bool IsEmpty()
    {
        return !item.activeSelf;
    }
    //아이템 클릭
    public void ClickItemSlot()
    {
        im.ClickItem(this);
        
    }

    public void SetItem(Sprite sprite)
    {
        item.GetComponent<Image>().sprite = sprite;
        item.SetActive(true);
    }
    
    public void RemoveItem()
    {
        item.GetComponent<Image>().sprite = null;
        item.SetActive(false);
    }
}
