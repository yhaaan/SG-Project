using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class FairyBoxManager : MonoBehaviour
{
    public static FairyBoxManager instance;
    public GameObject fairyBox;
    public GameObject FairySlot;
    public GameObject LockSlot;
    
    public FairyData fairyData;
    
    private void Awake()
    {
        instance = this;
    }



    public void CleanFairyBox()
    {
        for(int i = 0; i < fairyBox.transform.childCount; i++) Destroy(fairyBox.transform.GetChild(i).gameObject);
    }
    public void SetFairyBox(FairyData fairy)
    {
        fairyData = fairy;
        for(int i =0; i<15; i++)
        {
            if(i < FairyStatusSetting.instance.STR(fairyData.STR))
                Instantiate(FairySlot, fairyBox.transform);
            else
                Instantiate(LockSlot, fairyBox.transform);
        }
        
        //fairyBox에 fairy의 아이템을 넣어줌
        InputFairyItems(fairy);
    }

    public void InputFairyItems(FairyData fairy)
    {
        for(int i = 0; i < fairy.slotCount; i++)
        {
            ItemSlot slot = fairyBox.transform.GetChild(i).GetComponent<ItemSlot>();
            slot.SetFairySlot(ItemManager.instance.itemDatas[fairy.FindItems[i].Item1], fairy.FindItems[i].Item2);
        }
    }
    
    public void GetFairyItemsButton()
    {
        if (fairyData.slotCount == 0)
        {
            AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
            return;
        }
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Take);
        for (int i = 0; i < fairyData.slotCount; i++)
        {
            ItemManager.instance.itemDatas[fairyData.FindItems[i].Item1].ItemCount += fairyData.FindItems[i].Item2;
            fairyBox.transform.GetChild(i).GetComponent<ItemSlot>().RemoveItem();
        }
        fairyData.slotCount = 0;
        fairyData.FindItems.Clear();
        ItemInventoryManager.instance.InitInventory();
        FairyManager.instance.StartFarming(fairyData);
    }
}
