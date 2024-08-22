using System;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
public class SaveDataManager : MonoBehaviour
{
    public static SaveDataManager instance;
    [SerializeField]
    private GameObject npcList;
    private void Awake()
    {
        instance = this;
        npcList = GameObject.Find("NPC");
        
    }

    public void Start()
    {
        Invoke("SaveDataAuto",180);
    }

    private void LateUpdate()
    {
    }

    

    public void DeleteData()
    {
        PlayerPrefs.DeleteAll();
        ItemManager.instance.ResetItemCount();
        Debug.Log("삭제 완료");
    }

    public void SaveDataAuto()
    {
        SaveData();
        Invoke("SaveDataAuto",180);
    }
    public void SaveData()
    {
        PlayerPrefs.SetInt("SaveData",1); //세이브 데이터의 존재 유무의 데이터 
        PlayerPrefs.SetInt("Gold", GameManager.instance.gold);
        PlayerPrefs.SetInt("SpeedMode", GameManager.instance.SpeedMode ? 1 : 0);
        SaveItemData();
        SaveFairyData();
        SaveQuitTime();
        SaveFarmingTime();
        SaveNpcData();
        PlayerPrefs.Save();
        Debug.Log("저장 완료");
        
    }
    
    public void LoadData()
    {
        if (PlayerPrefs.GetInt("SaveData", 0) == 0)
        {
            ItemManager.instance.ResetItemCount();
            FairyManager.instance.fairyDatas[0].Locked = true;
            FairyManager.instance.fairyDatas[1].Locked = true;
            FairyManager.instance.fairyDatas[2].Locked = true;
            UIManager.instance.SpeedModeUI.SetActive(true);
            GameManager.instance.StopPlayer = true;
            Debug.Log("저장된 데이터가 없습니다.");
            return;
        }
        GameManager.instance.gold = PlayerPrefs.GetInt("Gold", 0);
        GameManager.instance.SpeedMode = PlayerPrefs.GetInt("SpeedMode", 0) == 1;
        LoadItemData();
        LoadFairyData();
        LoadQuitTime();
        LoadFarmingTime();
        LoadNpcData();
        Debug.Log("불러오기 완료");
    }

    #region SaveData
    
    //종료 시간 저장
    public void SaveQuitTime()
    {
        DateTime quitTime = DateTime.Now;
        string quitTimeString = quitTime.ToString("o");
        PlayerPrefs.SetString("QuitTime", quitTimeString);
        Debug.Log("저장한 시간 : " + quitTimeString);
    }

    public void SaveFarmingTime()
    {
        foreach (FairyFarming fairy in FairyManager.instance.fairyFarmings)
        {
            if(fairy.fairyData.Locked) continue;
            PlayerPrefs.SetFloat(fairy.fairyData.FairyType+"_RemainingTime", fairy.remainingTime);
        }
    }

    //아이템 데이터 저장
    public void SaveItemData()
    {
        foreach (var item in ItemManager.instance.itemDatas)
        {
            PlayerPrefs.SetInt("item_"+item.ItemID, item.ItemCount); //아이템의 개수 저장
            PlayerPrefs.SetInt("cube_"+item.ItemID+"_currentPieceCount", item.currentPieceCount); //큐브 조각 개수 저장
        }    
    }

    //페어리 데이터 저장 , 페어리 파밍 아이템 저장 
    public void SaveFairyData()
    {
        foreach (FairyData fairy in BlessingManager.instance.fairyData)
        {
            PlayerPrefs.SetInt(fairy.FairyType+"_Locked", fairy.Locked ? 1 : 0);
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

    public void SaveNpcData()
    {
        foreach(var npc in npcList.GetComponentsInChildren<npc>())
        {
            PlayerPrefs.SetInt(npc.NPC_name+"_Index", npc.dialogueIndex);
        }
    }

    #endregion

    #region LoadData
    public void LoadQuitTime()// 종료한 시간 로드
    {
        string quitTimeString = PlayerPrefs.GetString("QuitTime", "");
        DateTime quitTime = DateTime.Parse(quitTimeString);
        TimeSpan timeSpan = DateTime.Now - quitTime;
        int savedTime = (int)timeSpan.TotalSeconds;
        GameManager.instance.savedTime = savedTime;
        Debug.Log(DateTime.Now+"     "+quitTime);
        Debug.Log("저장된 시간 : " + savedTime);
        
    }
    public void LoadFarmingTime() //파밍 시간과 세이브타임프로세싱
    {
        foreach (FairyFarming fairy in FairyManager.instance.fairyFarmings)
        {
            if(fairy.fairyData.Locked) continue;
            fairy.remainingTime = PlayerPrefs.GetFloat(fairy.fairyData.FairyType+"_RemainingTime", FairyStatusSetting.instance.DEX(fairy.fairyData.DEX));
            fairy.SaveTimeProcessing(); // 일 단 여기다 둬 .....
        }
    }
    public void LoadItemData() //아이템 개수 , 큐브조각 개수 불러오기
    {
        foreach (var item in ItemManager.instance.itemDatas)
        {
            item.ItemCount = PlayerPrefs.GetInt("item_"+item.ItemID, 0); //아이템의 개수 불러오기
            item.currentPieceCount = PlayerPrefs.GetInt("cube_"+item.ItemID+"_currentPieceCount", 0); //큐브 조각 개수 불러오기
        }
    }
    public void LoadFairyData() //축복 능력치와 해금 여부 , 페어리 파밍 인벤 아이템 불러오기
    {
        foreach (FairyData fairy in BlessingManager.instance.fairyData)
        {
            fairy.Locked = PlayerPrefs.GetInt(fairy.FairyType+"_Locked", 1) == 1;
            if(fairy.Locked) continue;
            FairyManager.instance.FairyBtnUnlock((int)fairy.FairyType);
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
    public void LoadNpcData()
    {
        foreach(var npc in npcList.GetComponentsInChildren<npc>())
        {
            npc.SetIndex(PlayerPrefs.GetInt(npc.NPC_name+"_Index", 0));
        }
    } //NPC Index 로드

    #endregion
    
}
