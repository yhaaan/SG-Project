using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Collections;

public class FriggFairy : MonoBehaviour
{
    public List<ItemData> FindItems;
    public float time;

    // Update is called once per frame
    private void Awake()
    {
        FindItems = new List<ItemData>();
    }

    private void Start()
    {
        
        StartCoroutine(GetItems());
    }

    IEnumerator GetItems()
    {
        while (true)
        {
            int random = Random.Range(0, 5);
            ItemData item = ItemManager.instance.itemDic[ElementTypes.Frigg][ItemGrades.노말][random];
            FindItems.Add(item);
            Debug.Log("아이템을 찾았습니다! : " + item.ItemName);
            yield return new WaitForSeconds(time);
        }
    }
}
