using System.Collections;
using UnityEngine;

public class QuestList : MonoBehaviour
{
    public DialogueManager dm;
    public GameManager gm;
    public void TutorialQuest()
    {
        StartCoroutine(GetGold(5000));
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


    
    
    
    
    IEnumerator GetGold(int gold)
    {
        for(int i=0; i<gold/10 ; i++)
        {
            GameManager.instance.gold += 10;
            yield return new WaitForSeconds(0.001f);
        }
    }
}
