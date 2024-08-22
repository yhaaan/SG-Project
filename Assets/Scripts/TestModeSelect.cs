using UnityEngine;
using UnityEngine.UI;

public class TestModeSelect : MonoBehaviour
{
    public Text InfoText;
    

    public void CommonModebtn()
    {
        GameManager.instance.SpeedMode = false;   
        GameManager.instance.StopPlayer = false;
        UIManager.instance.SpeedModeUI.SetActive(false);
    }

    public void OnCommonMode()
    {
        InfoText.text = "기존의 설정대로 진행되는 일반 모드입니다.";
        
        
    }
    
    public void SpeedModebtn()
    {
        GameManager.instance.StopPlayer = false;
        GameManager.instance.SpeedMode = true;
        UIManager.instance.SpeedModeUI.SetActive(false);
        GameManager.instance.GetGold(100000);
        foreach (var item in ItemManager.instance.itemDatas)
        {
            item.requiredPieceCount = 3;
        }
    }
    public void OnSpeedMode()
    {
        InfoText.text = "오로지 테스트를 위한 모드입니다!!\n-아이템 얻는 속도 대폭 줄어듬-\n-10만 골드 획득-\n-등록 해야하는 아이템개수 3개로 통일-\n중간에 변경이 불가능 하며 다시 변경하려면 데이터를 초기화 해야합니다.";
    }
    
    
}
