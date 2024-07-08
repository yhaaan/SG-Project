using System;
using UnityEngine;




public class ItemManager : MonoBehaviour
{
    [Serializable]
    public struct ItemInfos 
    {
        public string 이름;
        public int 개수;
        public ItemSlot 슬롯;
    }
    
    
    
    public static ItemManager instance;
    public ItemData[] itemDatas;
    
    [Header("아이템 정보 [TESTING]")]
    public ItemInfos[] itemInfo;
    private void Awake()
    {
        instance = this;
        InfoInit();
    }
    
    //개발자용
    public void InfoInit()
    {
        itemInfo = new ItemInfos[itemDatas.Length];
        for (int i = 0; i < itemDatas.Length; i++)
        {
            itemInfo[i].이름 = itemDatas[i].ItemName;
            itemInfo[i].개수 = itemDatas[i].ItemCount;
            itemInfo[i].슬롯 = itemDatas[i].itemSlot;
        }
    }

    //빠른 개수 업데이트를 위한 개발자용
    private void LateUpdate()
    {
        for (int i = 0; i < itemDatas.Length; i++)
        {
            itemDatas[i].ItemCount = itemInfo[i].개수;
        }
    }
}



