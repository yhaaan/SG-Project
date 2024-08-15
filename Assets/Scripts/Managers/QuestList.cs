using System.Collections;
using UnityEngine;

public class QuestList : MonoBehaviour
{
    public DialogueManager dm;
    public GameManager gm;
    public void TutorialQuest()
    {
        GetGold(5000);
    }

    public void UnLockFrigg()
    {
        dm.SetChoiceButton("계약한다", "거절한다");
        dm.NoBtnEvent(3);
        if (gm.gold >= 5000)
        {
            dm.YesBtnEvent(1);
        }
        else
        {
            dm.YesBtnEvent(2);
        }
    }

    public void GetGold(int gold)
    {
        StartCoroutine(GoldUp(gold));
    }
    public void PayGold(int gold)
    {
        StartCoroutine(GoldDown(gold));
    }
    
    
    
    
    IEnumerator GoldUp(int gold)
    {
        for(int i=0; i<gold/100 ; i++)
        {
            gm.gold += 100;
            yield return new WaitForSeconds(0.001f);
        }
    }
    
    IEnumerator GoldDown(int gold)
    {
        for(int i=0; i<gold/100 ; i++)
        {
            gm.gold -= 100;
            yield return new WaitForSeconds(0.001f);
        }
    }
    
}
