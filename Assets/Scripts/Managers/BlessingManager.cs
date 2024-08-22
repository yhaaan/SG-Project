using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
public class BlessingManager : MonoBehaviour
{
    public static BlessingManager instance;

    #region publicData
    public FairyData[] fairyData;
    public FairyData currentFairyData;
    public Text TitleText;
    public Text InfoText;
    public Text LevelText;
    public Text BeforeText;
    public Text AfterText;
    public Text CostText;
    public Image bg_Image;
    public GameObject[] fillBars;
    #endregion
    [SerializeField]
    private FairyStatusSetting fss;
    
    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        fss = FairyStatusSetting.instance;
        InitSetting();
    }

    public void InitSetting()
    {
        SetFairyBlessing(fairyData[0]);
        SetInfoText(0);
        SetLevelUpText(4);
    }
    // 0: STR, 1: DEX, 2: INT, 3: LUK
    // 마우스오버에 사용
    public void SetInfoText(int num){
        
        switch (num)
        {
            case 0:
                InfoText.text = "힘(STR)\n요정이 최대로 보관 가능한 슬롯의 개수를 결정한다. 레벨이 높을 수록 더 많은 아이템을 보관할 수 있다.";
                break;
            case 1:
                InfoText.text = "민첩(DEX)\n요정이 아이템 하나를 가져오는 시간을 결정한다. 레벨이 높을 수록 더 짧은 시간이 소요된다.";
                break;
            case 2:
                InfoText.text = "지능(INT)\n요정이 가져오는 아이템의 등급을 결정한다. 레벨이 높을 수록 더 높은 등급의 아이템을 얻을 확률이 증가한다.";
                break;
            case 3:
                InfoText.text = "운(LUK)\n요정이 가져오는 아이템의 개수를 결정한다. 레벨이 높을 수록 더 많은 아이템을 가져온다.";
                break;
        }
    }
    
    public void SetLevelUpText(int num)
    {
        switch (num)
        {
            case 0: //STR
                if (currentFairyData.STR == 10)
                {
                    LevelText.text = "LV.MAX";
                    BeforeText.text = "보관가능슬롯\n"+fss.STR(currentFairyData.STR) +"개";
                    AfterText.text = "";
                    CostText.text = "";
                    return;
                }
                LevelText.text = "LV."+currentFairyData.STR+"  →  LV."+(currentFairyData.STR+1);
                BeforeText.text = "보관가능슬롯\n"+fss.STR(currentFairyData.STR) +"개";
                AfterText.text = "보관가능슬롯\n"+fss.STR(currentFairyData.STR+1) +"개";
                CostText.text = "비용 : "+fss.CostSTR(currentFairyData.STR)+"G";
                break;
            case 1://DEX
                if (currentFairyData.DEX == 10)
                {
                    LevelText.text = "LV.MAX";
                    BeforeText.text = "소요시간\n"+fss.DEX(currentFairyData.DEX)/60f +"분";
                    AfterText.text = "";
                    CostText.text = "";
                    return;
                }
                LevelText.text = "LV."+currentFairyData.DEX+"  →  LV."+(currentFairyData.DEX+1);
                BeforeText.text = "소요시간\n"+fss.DEX(currentFairyData.DEX)/60f +"분";
                AfterText.text = "소요시간\n"+fss.DEX(currentFairyData.DEX+1)/60f +"분";
                CostText.text = "비용 : "+fss.CostDEX(currentFairyData.DEX)+"G";
                break;
            case 2://INT
                if (currentFairyData.INT == 10)
                {
                    LevelText.text = "LV.MAX";
                    BeforeText.text = "노말 " + fss.INT(currentFairyData.INT)[0]*100 + "%\n" +
                                      "레어 " + fss.INT(currentFairyData.INT)[1]*100 + "%\n" +
                                      "에픽 " + fss.INT(currentFairyData.INT)[2]*100 + "%\n" +
                                      "유니크 " + fss.INT(currentFairyData.INT)[3]*100 + "%\n" +
                                      "레전더리 " + fss.INT(currentFairyData.INT)[4]*100 + "%";
                    AfterText.text = "";
                    CostText.text = "";
                    return;
                }
                LevelText.text = "LV."+currentFairyData.INT+"  →  LV."+(currentFairyData.INT+1);
                BeforeText.text = "노말 " + fss.INT(currentFairyData.INT)[0]*100 + "%\n" +
                                  "레어 " + fss.INT(currentFairyData.INT)[1]*100 + "%\n" +
                                  "에픽 " + fss.INT(currentFairyData.INT)[2]*100 + "%\n" +
                                  "유니크 " + fss.INT(currentFairyData.INT)[3]*100 + "%\n" +
                                  "레전더리 " + fss.INT(currentFairyData.INT)[4]*100 + "%";
                AfterText.text = "노말 " + fss.INT(currentFairyData.INT+1)[0]*100 + "%\n" +
                                "레어 " + fss.INT(currentFairyData.INT+1)[1]*100 + "%\n" +
                                "에픽 " + fss.INT(currentFairyData.INT+1)[2]*100 + "%\n" +
                                "유니크 " + fss.INT(currentFairyData.INT+1)[3]*100 + "%\n" +
                                "레전더리 " + fss.INT(currentFairyData.INT+1)[4]*100 + "%";
                CostText.text = "비용 : "+fss.CostINT(currentFairyData.INT)+"G";
                break;
            case 3://LUK
                if (currentFairyData.LUK == 10)
                {
                    LevelText.text = "LV.MAX";
                    BeforeText.text = "1개 " + fss.LUK(currentFairyData.LUK)[0]*100 + "%\n" +
                                      "3~4개 " + fss.LUK(currentFairyData.LUK)[1]*100 + "%\n" +
                                      "6~7개 " + fss.LUK(currentFairyData.LUK)[2]*100 + "%\n" +
                                      "9~10개 " + fss.LUK(currentFairyData.LUK)[3]*100 + "%\n" +
                                      "15개 " + fss.LUK(currentFairyData.LUK)[4]*100 + "%";
                    AfterText.text = "";
                    CostText.text = "";
                    return;
                }
                LevelText.text = "LV."+currentFairyData.LUK+"  →  LV."+(currentFairyData.LUK+1);
                BeforeText.text = "1개 " + fss.LUK(currentFairyData.LUK)[0]*100 + "%\n" +
                                  "3~4개 " + fss.LUK(currentFairyData.LUK)[1]*100 + "%\n" +
                                  "6~7개 " + fss.LUK(currentFairyData.LUK)[2]*100 + "%\n" +
                                  "9~10개 " + fss.LUK(currentFairyData.LUK)[3]*100 + "%\n" +
                                  "15개 " + fss.LUK(currentFairyData.LUK)[4]*100 + "%";
                AfterText.text = "1개 " + fss.LUK(currentFairyData.LUK+1)[0]*100 + "%\n" +
                                 "3~4개 " + fss.LUK(currentFairyData.LUK+1)[1]*100 + "%\n" +
                                 "6~7개 " + fss.LUK(currentFairyData.LUK+1)[2]*100 + "%\n" +
                                 "9~10개 " + fss.LUK(currentFairyData.LUK+1)[3]*100 + "%\n" +
                                 "15개 " + fss.LUK(currentFairyData.LUK+1)[4]*100 + "%";
                CostText.text = "비용 : "+fss.CostLUK(currentFairyData.LUK)+"G";
                break;
            case 4://default
                LevelText.text = "SUM LV."+(currentFairyData.STR+currentFairyData.DEX+currentFairyData.INT+currentFairyData.LUK);
                BeforeText.text = "";
                AfterText.text = "";
                CostText.text = "";
                break;
        }
    }
    
    public void SetFairyBlessing(FairyData fairy)
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        currentFairyData = fairy;
        SetTextAndColor();
        SetStatBars();
        SetInfoText(0);
        SetLevelUpText(4);
    }

    private void SetTextAndColor()
    {
        bg_Image.color = currentFairyData.FairyColor()+new Color(0.5f,0.5f,0.5f,1f);

        switch (currentFairyData.FairyType)
        {
            case FairyTypes.Frigg:
                TitleText.text = "프리그의 축복";
                break;
            case FairyTypes.Nanna:
                TitleText.text = "난나의 축복";
                break;
            case FairyTypes.Njord:
                TitleText.text = "요르드의 축복";
                break;
        }
    }
    private void SetStatBars()
    {
        SetFillBar(fillBars[0], currentFairyData.STR);
        SetFillBar(fillBars[1], currentFairyData.DEX);
        SetFillBar(fillBars[2], currentFairyData.INT);
        SetFillBar(fillBars[3], currentFairyData.LUK);
    }
    
    //SetStatBars()에서 사용
    private void SetFillBar(GameObject fillBar, int level)
    {
        int xValue = 10+50*level;
        if (level == 10) xValue = 500;
        fillBar.GetComponent<RectTransform>().sizeDelta = new Vector2(xValue, 75);
    }

    public void LevelUpStatButton(int num)
    {
        //조건에 맞으면 레벨업
        
        switch (num)
        {
            case 0:
                if (currentFairyData.STR < 10)
                {
                    if (GameManager.instance.gold < fss.CostSTR(currentFairyData.STR))
                    {
                        AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
                        InfoText.text = "골드가 부족합니다!";
                        return;
                    }
                    AudioManager.instance.PlaySfx(AudioManager.Sfx.LevelUp);
                    currentFairyData.STR++;
                    SetFillBar(fillBars[0], currentFairyData.STR);
                    GameManager.instance.PayGold(fss.CostSTR(currentFairyData.STR));
                }
                else AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
                break;
            case 1:
                
                if (currentFairyData.DEX < 10)
                {
                    
                    if (GameManager.instance.gold < fss.CostDEX(currentFairyData.DEX))
                    {
                        AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
                        InfoText.text = "골드가 부족합니다!";
                        return;
                    }
                    AudioManager.instance.PlaySfx(AudioManager.Sfx.LevelUp);
                    currentFairyData.DEX++;
                    SetFillBar(fillBars[1], currentFairyData.DEX);
                    GameManager.instance.PayGold(fss.CostDEX(currentFairyData.DEX));
                }else AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
                break;
            case 2:
                if (currentFairyData.INT < 10)
                {
                   
                    if (GameManager.instance.gold < fss.CostINT(currentFairyData.INT))
                    {
                        AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
                        InfoText.text = "골드가 부족합니다!";
                        return;
                    }
                    AudioManager.instance.PlaySfx(AudioManager.Sfx.LevelUp);
                    currentFairyData.INT++;
                    SetFillBar(fillBars[2], currentFairyData.INT);
                    GameManager.instance.PayGold(fss.CostINT(currentFairyData.INT));
                }else AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
                break;
            case 3:
                if (currentFairyData.LUK < 10)
                {
                    
                    if (GameManager.instance.gold < fss.CostLUK(currentFairyData.LUK))
                    {
                        AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
                        InfoText.text = "골드가 부족합니다!";
                        return;
                    }
                    AudioManager.instance.PlaySfx(AudioManager.Sfx.LevelUp);
                    currentFairyData.LUK++;
                    SetFillBar(fillBars[3], currentFairyData.LUK);
                    GameManager.instance.PayGold(fss.CostLUK(currentFairyData.LUK));
                }else AudioManager.instance.PlaySfx(AudioManager.Sfx.Denied);
                break;
        }
    }
}
