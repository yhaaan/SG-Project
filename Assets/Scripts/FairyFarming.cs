using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Collections;


public class FairyFarming : MonoBehaviour
{
    
    public FairyData fairyData;
    private FairyStatusSetting fss;
    public bool isFarming;
    [SerializeField]
    private float farmingTime;
    private List<float> probabilityINT;
    private List<float> probabilityLUK;
    //높은 등급의 아이템을 찾을 확률 LevelPoint에 영향을 받음
    
    
    private void Awake()
    {
        fss = FairyStatusSetting.instance;
        SetFarmingTime();
        SetProbabilityINT();
        SetProbabilityLUK();
        fairyData.slotCount = 0;
    }

    private void Start()
    {
        StartFarming();
    }

    private void Update()
    {
        //test 키로 켜는게 아니라 대화로 여는거라 매개변수를 여기서 전달해야함
        if (Input.GetKeyDown(KeyCode.F))
        {
            UIManager.instance.OnFairyInvenUI(fairyData);
        }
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
        StopCoroutine(FindItems());
        isFarming = false;
    }
    IEnumerator FindItems()
    {
        Debug.Log("아이템을 찾기 시작합니다.");
        while (true)
        {
            while (fairyData.slotCount >= fss.STR(fairyData.STR))
            {
                Debug.Log("아이템을 더 이상 찾을 수 없습니다.");
                isFarming = false;
                yield break;
            }
            SetFarmingTime();
            yield return new WaitForSeconds(farmingTime);
            GetItem();
        }
    }

    public void GetItem()
    {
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
        if(UIManager.instance.FairyFarmingUI.activeSelf)
            FairyBoxManager.instance.SetFairyBox(fairyData);
    }
    
    public void SetFarmingTime()
    {
        farmingTime = FairyStatusSetting.instance.DEX(fairyData.DEX);
    } //시간을 설정함
    public void SetProbabilityINT()
    {
        probabilityINT = fss.INT(fairyData.INT);
    } //등급 확률을 설정함
    public void SetProbabilityLUK()
    {
        probabilityLUK = fss.LUK(fairyData.LUK);
    } //개수 확률을 설정함
    public ItemGrades GetItemGrade()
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
    } //아이템 등급을 찾음
    public int GetItemQuantity()
    {
        float randomPoint = Random.Range(0f, 1f);
        for (int i = 0; i < 5; i++)
        {
            if (randomPoint <= probabilityLUK[i])
            {
                return i+1;
            }
            else
            {
                randomPoint -= probabilityLUK[i];
            }
        }
        Debug.LogError("아이템 등급을 찾지 못했습니다.");
        return 0;
    } //아이템 개수를 찾음
}
