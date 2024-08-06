using System;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
public class SaveDataManager : MonoBehaviour
{
    public static SaveDataManager instance;
    private void Awake()
    {
        instance = this;
    }

    public void DeleteData()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("삭제 완료");
    }
    public void SaveData()
    {
        SaveItemData();
        SaveFairyData();
        Debug.Log("저장 완료");
    }
    
    public void LoadData()
    {
        LoadItemData();
        LoadFairyData();
        Debug.Log("불러오기 완료");
    }
    public void SaveItemData()
    {
        foreach (var item in ItemManager.instance.itemDatas)
        {
            PlayerPrefs.SetInt("item_"+item.ItemID, item.ItemCount); //아이템의 개수 저장
            PlayerPrefs.SetInt("cube_"+item.ItemID+"_currentPieceCount", item.currentPieceCount); //큐브 조각 개수 저장
        }    
    }

    public void SaveFairyData()
    {
        foreach (FairyData fairy in BlessingManager.instance.fairyData)
        {
            if(fairy.Locked) continue;
            PlayerPrefs.SetInt(fairy.FairyType+"_STR", fairy.STR); //
            PlayerPrefs.SetInt(fairy.FairyType+"_DEX", fairy.DEX); //
            PlayerPrefs.SetInt(fairy.FairyType+"_INT", fairy.INT); //
            PlayerPrefs.SetInt(fairy.FairyType+"_LUK", fairy.LUK); //
            PlayerPrefs.SetInt(fairy.FairyType+"_slotCount", fairy.slotCount);
            for (int i = 0; i < fairy.slotCount; i++)
            {
                PlayerPrefs.DeleteKey(fairy.FairyType+"_FindItem_ID_"+i);
                PlayerPrefs.DeleteKey(fairy.FairyType+"_FindItems_Quantity_"+i);
                PlayerPrefs.SetInt(fairy.FairyType+"_FindItem_ID_"+i,fairy.FindItems[i].Item1); //
                PlayerPrefs.SetInt(fairy.FairyType+"_FindItems_Quantity_"+i, fairy.FindItems[i].Item2); //
            }
        }
    }

    
    public void LoadItemData()
    {
        foreach (var item in ItemManager.instance.itemDatas)
        {
            item.ItemCount = PlayerPrefs.GetInt("item_"+item.ItemID, 0); //아이템의 개수 불러오기
            item.currentPieceCount = PlayerPrefs.GetInt("cube_"+item.ItemID+"_currentPieceCount", 0); //큐브 조각 개수 불러오기
        }
    }
    public void LoadFairyData()
    {
        foreach (FairyData fairy in BlessingManager.instance.fairyData)
        {
            if(fairy.Locked) continue;
            fairy.STR = PlayerPrefs.GetInt(fairy.FairyType+"_STR", 0);
            fairy.DEX = PlayerPrefs.GetInt(fairy.FairyType+"_DEX", 0);
            fairy.INT = PlayerPrefs.GetInt(fairy.FairyType+"_INT", 0);
            fairy.LUK = PlayerPrefs.GetInt(fairy.FairyType+"_LUK", 0);
            fairy.slotCount = PlayerPrefs.GetInt(fairy.FairyType+"_slotCount", 0);
            for (int i = 0; i < fairy.slotCount; i++)
            {
                fairy.FindItems.Add(new Tuple<int, int>(PlayerPrefs.GetInt(fairy.FairyType+"_FindItem_ID_"+i, 0), 
                    PlayerPrefs.GetInt(fairy.FairyType+"_FindItems_Quantity_"+i, 0)));
            }
        }
    }
}
