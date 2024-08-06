using System;
using UnityEngine;
using System.Collections.Generic;




public class ItemManager : MonoBehaviour
{
    public static ItemManager instance;
    

    public List<ItemData> itemDatas;
    [SerializeField]
    public Dictionary<FairyTypes, Dictionary<ItemGrades, List<ItemData>>> itemDic;
    /*예시
        * itemDic[ElementTypes.Frigg][ItemGrades.Common][3]
     */
    
    
    private void Awake()
    {
        instance = this;
        InitItemDic();
        
    }


    private void InitItemDic()
    {
        itemDic = new Dictionary<FairyTypes, Dictionary<ItemGrades, List<ItemData>>>();
        foreach (FairyTypes type in Enum.GetValues(typeof(FairyTypes)))
        {
            itemDic[type] = new Dictionary<ItemGrades, List<ItemData>>();
            foreach (ItemGrades grade in Enum.GetValues(typeof(ItemGrades)))
            {
                itemDic[type][grade] = new List<ItemData>();
            }
        }
        
        AddItemDic();
    }

    private void AddItemDic()
    {
        foreach (ItemData data in itemDatas)
        {
            itemDic[data.FairyType][data.ItemGrade].Add(data);
        }
        //TestPrint();
    }


    private void TestPrint()
    {
        int i = 0;
        foreach (var type in  Enum.GetValues(typeof(FairyTypes)))
        {
            foreach (var grade in Enum.GetValues(typeof(ItemGrades)))
            {
                if (itemDic[(FairyTypes)type][(ItemGrades)grade].Count == 0)
                {
                    Debug.Log((FairyTypes)type+" "+(ItemGrades)grade+" null");
                    continue;
                }

                foreach (var item in itemDic[(FairyTypes)type][(ItemGrades)grade])
                {
                    Debug.Log(i+" "+item.FairyType+" "+item.ItemGrade+" " + item.ItemName);
                    i++;
                }
            }
        }
    }
}



