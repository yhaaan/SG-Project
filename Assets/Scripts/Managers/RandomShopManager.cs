using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class RandomShopManager : MonoBehaviour
{
    public Text infoText;
    public ItemSlot getItemSlot;
    public Text getText;
    private int[] costs = {3000, 7000, 10000, 100000,999999};

    private void Start()
    {
        OffItemSlot();
    }

    public void GetRandomItem(int grade)
    {
        if (GameManager.instance.gold < costs[grade])
        {
            AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
            infoText.text = "힘멜 : 어이어이! 정화 비용이 부족한거 같은데? \n정화 비용을 가지고 다시 와!";
            return;
        }
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Take);
        PayCost(grade);
        FairyTypes randomfairyType = (FairyTypes)Random.Range(0, 3);
        ItemData ranItem = ItemManager.instance.itemDic[randomfairyType][(ItemGrades)grade][Random.Range(0, 5)];
        ItemManager.instance.itemDatas[ranItem.ItemID].ItemCount++;
        ItemInventoryManager.instance.InitInventory();
        GetItemSlotSet(ranItem);
    }

    private void GetItemSlotSet(ItemData item)
    {
        CancelInvoke("OffItemSlot");
        getItemSlot.gameObject.SetActive(true);
        getItemSlot.SetFairySlot(item,1);
        getText.text = item.ItemName + "을(를) 획득했습니다!";
        getText.color = item.GradeColor();
        Invoke("OffItemSlot", 2f);
    }
    
    private void OffItemSlot()
    {
        getItemSlot.gameObject.SetActive(false);
        ItemInventoryManager.instance.itemDetail.gameObject.SetActive(false);
    }
    private void PayCost(int grade)
    {
        switch (grade)
        {
            case 0:
                GameManager.instance.PayGold(costs[0]);
                break;
            case 1:
                GameManager.instance.PayGold(costs[1]);
                break;
            case 2:
                GameManager.instance.PayGold(costs[2]);
                break;
            case 3:
                GameManager.instance.PayGold(costs[3]);
                break;
            case 4:
                GameManager.instance.PayGold(costs[4]);
                break;
        }
    }

    public void InfoTextSet(int grade)
    {
        ItemGrades gradeText = (ItemGrades)grade;
        string goldText = costs[grade].ToString();
        infoText.text = gradeText+" 등급이라는 사실만 겨우 알아볼 수 있을 정도로\n사악한 기운으로 뒤덮인 여신의 아이템이다\n정화하려면 "+goldText+" 골드가 필요하다\n";
    }
    
    public void InfoTextExit()
    {
        infoText.text = "용사 힘멜이 사악한 악당을 \n무찌르고 얻은 여신의 아이템들이다.\n너무나 사악한 기운으로 뒤덮인 탓에\n등급을 제외하고는 어떤 아이템인지 전혀 알 수없다.";
    }
}
