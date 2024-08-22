using System;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject CurrentUI;
    private FairyData currentFairyBox;
    [Header("UI")] 
    public GameObject SettingUI;
    public GameObject SpeedModeUI;
    public GameObject CubeUI;
    public GameObject FairyFarmingUI;
    public GameObject ItemInvenUI;
    public GameObject BlessingUI;
    public GameObject RandomShopUI;
    public GameObject SantaShopUI;
    [Header("etc")]
    public GameObject Background;
    public GameObject ItemDetail;
    [Header("HUD")]
    public Text GoldText;
    
    
    private void Awake()
    {
        instance = this;
        CubeUI.SetActive(true);
        FairyFarmingUI.SetActive(true);
        ItemInvenUI.SetActive(true);
        BlessingUI.SetActive(true);
        RandomShopUI.SetActive(true);
        SantaShopUI.SetActive(true);
        SettingUI.SetActive(true);
    }

    private void Start()
    {
        CubeUI.SetActive(false);
        FairyFarmingUI.SetActive(false);
        ItemInvenUI.SetActive(false);
        BlessingUI.SetActive(false);
        Background.SetActive(false);
        RandomShopUI.SetActive(false);
        ItemDetail.SetActive(false);
        SantaShopUI.SetActive(false);
        SettingUI.SetActive(false);
    }
    
    
    void Update()
    {
        GoldText.text = GameManager.instance.displayGold.ToString("N0");
        
        #region test

        if (GameManager.instance.TestMode)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                OnCubeUI();
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                OnBlessingUI();
            }

            //test 키로 켜는게 아니라 대화로 여는거라 매개변수를 여기서 전달해야함
            if (Input.GetKeyDown(KeyCode.F1))
            {
                OnFairyInvenUI(BlessingManager.instance.fairyData[0]);
            }

            if (Input.GetKeyDown(KeyCode.F2))
            {
                OnFairyInvenUI(BlessingManager.instance.fairyData[1]);
            }

            if (Input.GetKeyDown(KeyCode.F3))
            {
                OnFairyInvenUI(BlessingManager.instance.fairyData[2]);
            }
        }

        #endregion
        
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            ESC();
        }
    }

    public void ESC()
    {
        
        if (CurrentUI != null)
        {
            if(CurrentUI == CubeUI) OnCubeUI();
            else if (CurrentUI == FairyFarmingUI) OnFairyInvenUI(currentFairyBox);
            else if (CurrentUI == BlessingUI) OnBlessingUI();
            else if(CurrentUI == RandomShopUI) OnRandomShopUI();
            else if(CurrentUI == SantaShopUI) OnSantaShopUI();
            CurrentUI = null;
            return;
        }
        OnSetttingUI();
    }
    public void OnCubeUI()
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        OnEtc();
        if(CubeUI.activeSelf)
        {
            CubeUI.SetActive(false);
            ItemInvenUI.SetActive(false);
            OffItemDetail();
            GameManager.instance.StopPlayer = false;
            GameManager.instance.StopTalk = false;
            return;
        }
        CurrentUI = CubeUI;
        CubeUI.SetActive(true);
        CubeUI.transform.Find("SelectElementView").gameObject.SetActive(true);
        CubeUI.transform.Find("CubeView").gameObject.SetActive(false);
        GameManager.instance.StopPlayer = true;
        GameManager.instance.StopTalk = true;

        ItemInvenUI.SetActive(true);
    }
    public void OnFairyInvenUI(FairyData fairy)
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        OnEtc();
        if (FairyFarmingUI.activeSelf)
        {
            FairyBoxManager.instance.CleanFairyBox();
            FairyFarmingUI.SetActive(false);
            DialogueManager.instance.EndTalk();
            OffItemDetail();
            return;
        }
        CurrentUI = FairyFarmingUI;
        currentFairyBox = fairy;
        FairyFarmingUI.SetActive(true);
        FairyBoxManager.instance.SetFairyBox(fairy);
    }
    public void OnBlessingUI()
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        OnEtc();
        GameManager.instance.StopPlayer = !GameManager.instance.StopPlayer;
        GameManager.instance.StopTalk = !GameManager.instance.StopTalk;
        BlessingUI.SetActive(!BlessingUI.activeSelf);
        BlessingManager.instance.InitSetting();
        CurrentUI = BlessingUI;
    }
    
    public void OnRandomShopUI()
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        OnEtc();
        if(RandomShopUI.activeSelf)
        {
            RandomShopUI.SetActive(false);
            OffItemDetail();
            DialogueManager.instance.EndTalk();
            return;
        }
        CurrentUI = RandomShopUI;
        RandomShopUI.SetActive(true);
    }
    
    public void OnSantaShopUI()
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        OnEtc();
        if(SantaShopUI.activeSelf)
        {
            SantaShopUI.SetActive(false);
            ItemInvenUI.SetActive(false);
            OffItemDetail();
            GameManager.instance.StopPlayer = false;
            GameManager.instance.StopTalk = false;
            return;
        }
        CurrentUI = SantaShopUI;
        SantaShopUI.SetActive(true);
        ItemInvenUI.SetActive(true);
        GameManager.instance.StopPlayer = true;
        GameManager.instance.StopTalk = true;
    }
    public void OnSetttingUI()
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
        OnEtc();
        if(SettingUI.activeSelf)
        {
            SettingUI.SetActive(false);
            GameManager.instance.StopPlayer = false;
            GameManager.instance.StopTalk = false;
            return;
        }
        SettingUI.SetActive(true);
        GameManager.instance.StopPlayer = true;
        GameManager.instance.StopTalk = true;
    }
    public void OnEtc()
    {
        Background.SetActive(!Background.activeSelf);
    }

    public void OffItemDetail()
    {
        ItemDetail.SetActive(false);
    }
}
