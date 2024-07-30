using System;
using UnityEngine;
using System.Collections.Generic;




public class ItemManager : MonoBehaviour
{
    public static ItemManager instance;
    

    public List<ItemData> itemDatas;
    [SerializeField]
    public Dictionary<ElementTypes, Dictionary<ItemGrades, List<ItemData>>> itemDic;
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
        itemDic = new Dictionary<ElementTypes, Dictionary<ItemGrades, List<ItemData>>>();
        foreach (ElementTypes type in Enum.GetValues(typeof(ElementTypes)))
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
            itemDic[data.ElementType][data.ItemGrade].Add(data);
        }
        //TestPrint();
    }


    private void TestPrint()
    {
        int i = 0;
        foreach (var type in  Enum.GetValues(typeof(ElementTypes)))
        {
            foreach (var grade in Enum.GetValues(typeof(ItemGrades)))
            {
                if (itemDic[(ElementTypes)type][(ItemGrades)grade].Count == 0)
                {
                    Debug.Log((ElementTypes)type+" "+(ItemGrades)grade+" null");
                    continue;
                }

                foreach (var item in itemDic[(ElementTypes)type][(ItemGrades)grade])
                {
                    Debug.Log(i+" "+item.ElementType+" "+item.ItemGrade+" " + item.ItemName);
                    i++;
                }
            }
        }
    }
}



