using System.Collections;
using UnityEngine;

public class QuestList : MonoBehaviour
{
    public static QuestList instance;
    public DialogueManager dm;
    public GameManager gm;
    public npc TutoDialog;
    private void Awake()
    {
        instance = this;
    }
    
    public void Tutorial4() // 튜토가 골드를 주는 퀘스트
    {
        gm.GetGold(100000000);
    }

    //처음 튜토리얼 퀘스트 :: 프리그를 해금하기
    public void UnLockFrigg()
    {
        dm.LockNextTalk();
        dm.SetChoiceButton("신뢰를 보인다", "거절한다");
        dm.NoBtnEvent(6);
        if (gm.gold >= 100000000)
        {
            dm.YesBtnEvent(1);
        }
        else
        {
            dm.YesBtnEvent(5);
        }
    }
    
    public void UnLockNanna()
    {
        dm.LockNextTalk();
        dm.SetChoiceButton("2만 골드를 준다", "다음에 온다");
        dm.NoBtnEvent(6);
        if (gm.gold >= 20000)
        {
            dm.YesBtnEvent(1);
        }
        else
        {
            dm.YesBtnEvent(3);
        }
    }
    
    public void UnLockNjord()
    {
        dm.LockNextTalk();
        dm.SetChoiceButton("신뢰를 보인다", "다음에 온다");
        dm.NoBtnEvent(5);
        if (gm.gold >= 50000)
        {
            dm.YesBtnEvent(1);
        }
        else
        {
            dm.YesBtnEvent(4);
        }
    }

    public void SetTutoEnding()
    {
        string text;
        int current = ItemManager.instance.TotalCurrentPieceCount();
        int total = ItemManager.instance.TotalRequiredPieceCount();
        if (current == total)
        {
            text = "자네.. 큐브를 완성했군, 정말 고맙네.";
            TutoDialog.dialogues[6].texts[1] = text;
            TutoDialog.SetIndex(7);
            return;
        }
        text = "지금까지 자네는 큐브에 " + current + "개의 아이템을 등록했다네,\n " + total + "개 까지 좀만 힘내주게나.";
        TutoDialog.dialogues[6].texts[1] = text;
    }
    
}
