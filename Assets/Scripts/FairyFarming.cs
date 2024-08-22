using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Collections;


public class FairyFarming : MonoBehaviour
{
    
    public FairyData fairyData;
    public bool isFarming;
    [SerializeField]
    public float farmingTime; //파밍에 걸리는 시간
    public float remainingTime; //파밍까지 남은시간
    public float savedTime; //저장된 시간
    private List<float> probabilityINT;
    private List<float> probabilityLUK;
    //높은 등급의 아이템을 찾을 확률 LevelPoint에 영향을 받음
    
    
    private void Awake()
    {
        fairyData.slotCount = 0;
    }

    private void Start()
    {
    }

    public void SaveTimeProcessing()
    {
        if(fairyData.Locked) return;
        SetFarmingTime();
        savedTime = GameManager.instance.savedTime;
        savedTime += farmingTime - remainingTime;
        int itemCount = (int)(savedTime / farmingTime);
        remainingTime = farmingTime - (savedTime % farmingTime);
        Debug.Log(savedTime +"초 "+ itemCount+"개");
        for (int i = 0; i < itemCount; i++)
        {
            if (fairyData.slotCount >= FairyStatusSetting.instance.STR(fairyData.STR))
            {
                Debug.Log((i+1)+"개의 아이템을 찾음.");
                return;
            }
            GetItem();
        }
        StartFarming();
    }
    
    public void StartFarming()
    {
        if (isFarming)
        {
            Debug.Log("이미 아이템을 찾고 있습니다.");
            return;
        }
        isFarming = true;
        StartCoroutine(FindItems());
    }
    public void StopFarming()
    {
        isFarming = false;
    }
    IEnumerator FindItems()
    {
        Debug.Log(fairyData.FairyType+" 파밍 시작");
        while (true)
        {
            if(isFarming == false) yield break;
            while (fairyData.slotCount >= FairyStatusSetting.instance.STR(fairyData.STR)) //슬롯 꽉차면 파밍 종료
            {
                Debug.Log("아이템을 더 이상 찾을 수 없습니다.");
                isFarming = false;
                yield break;
            }
            SetFarmingTime(); //파밍 시간 설정
            if(remainingTime <= 0) remainingTime = farmingTime;
            while (remainingTime > 0)
            {
                remainingTime -= Time.deltaTime;
                yield return null; //다음 프레임까지 대기
            }
            GetItem();
        }
    }
    public void GetItem()
    {
        if(fairyData.slotCount >= FairyStatusSetting.instance.STR(fairyData.STR)) return;
        SetProbabilityINT();
        SetProbabilityLUK();
        ItemGrades grade;
        int itemQuantity;
        grade = GetItemGrade();
        itemQuantity = GetItemQuantity();
        
        ItemData item = ItemManager.instance.itemDic[fairyData.FairyType][grade][Random.Range(0, 5)];
        Debug.Log(grade+"_" + item.ItemName +"_"+itemQuantity + " 개");
        fairyData.FindItems.Add(new Tuple<int, int>(item.ItemID,itemQuantity));
        fairyData.slotCount++;
            
        //켜놧을때 아이템 갱신해줌 
        if(UIManager.instance.FairyFarmingUI.activeSelf && FairyBoxManager.instance.fairyData == fairyData)
            FairyBoxManager.instance.InputFairyItems(fairyData);
    }

    
    #region SetParameters
    private void SetFarmingTime()
    {
        farmingTime = FairyStatusSetting.instance.DEX(fairyData.DEX);
    } //시간을 설정함
    private void SetProbabilityINT()
    {
        probabilityINT = FairyStatusSetting.instance.INT(fairyData.INT);
    } //등급 확률을 설정함
    private void SetProbabilityLUK()
    {
        probabilityLUK =  FairyStatusSetting.instance.LUK(fairyData.LUK);
    } //개수 확률을 설정함
    private ItemGrades GetItemGrade()
    {
        float randomPoint = Random.Range(0f, 1f);
        for (int i = 0; i < 5; i++)
        {
            if (randomPoint <= probabilityINT[i])
            {
                return (ItemGrades)i;
            }
            else
            {
                randomPoint -= probabilityINT[i];
            }
        }
        Debug.LogError("아이템 등급을 찾지 못했습니다.");
        return ItemGrades.노말;
    } //아이템 등급을 뽑음
    private int GetItemQuantity()
    {
        float randomPoint = Random.Range(0f, 1f);
        for (int i = 0; i < 5; i++)
        {
            if (randomPoint <= probabilityLUK[i])
            {
                if(i==0) return 1; // 1개 
                if (i == 1) return Random.Range(3, 5); // 3~4개
                if (i == 2) return Random.Range(6, 8); // 6~7개
                if (i == 3) return Random.Range(9, 11);//9~10개 
                if (i == 4) return 15;//15개
            }
            else
            {
                randomPoint -= probabilityLUK[i];
            }
        }
        Debug.LogError("아이템 등급을 찾지 못했습니다.");
        return 0;
    } //아이템 개수를 뽑음
    #endregion
    
}
