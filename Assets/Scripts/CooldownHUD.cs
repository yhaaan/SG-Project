using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CooldownHUD : MonoBehaviour
{
    public FairyFarming fairy;
    private GameObject cooldownHUD;
    private Image CooldownImage;

    private Image fairyImage;
    private GameObject FullText;
    [Header("DetailTimeHUD")]
    private GameObject detailTime;
    private Text timeText;
    private Text countText;
    
    private EventTrigger eventTrigger;

    private void Awake()
    {
        cooldownHUD = this.gameObject;
        fairyImage = cooldownHUD.transform.Find("Icon").GetComponent<Image>();
        CooldownImage = cooldownHUD.transform.Find("CooldownImage").GetComponent<Image>();
        FullText = cooldownHUD.transform.Find("FullText").gameObject;
        detailTime = cooldownHUD.transform.Find("DetailTime").gameObject;
        timeText = detailTime.transform.Find("TimeText").GetComponent<Text>();
        countText = detailTime.transform.Find("CountText").GetComponent<Text>();
    }

    public void Start()
    {
        FairyManager.instance.UnlockFairyEvent += ShowCoolDownHUD;
        ShowCoolDownHUD((int)fairy.fairyData.FairyType);
        EventTriggerSet();
    }

    public void LateUpdate()
    {
        if (fairy.fairyData.Locked) return;
        CooldownImage.fillAmount = fairy.remainingTime / fairy.farmingTime;
        if (fairy.fairyData.slotCount >= FairyStatusSetting.instance.STR(fairy.fairyData.STR))
        {
            FullText.SetActive(true);
            fairyImage.sprite = FairyManager.instance.fairyOverSprites[(int)fairy.fairyData.FairyType];
        }
        else
        {
            FullText.SetActive(false);
            fairyImage.sprite = FairyManager.instance.fairySprites[(int)fairy.fairyData.FairyType];
        }
        DetailTextSet();

    }

    public void ShowCoolDownHUD(int fairyType)
    {
        if(fairyType != (int)fairy.fairyData.FairyType) return;
        
        if(fairy.fairyData.Locked)
        {
            cooldownHUD.SetActive(false);
            return;
        }
        cooldownHUD.SetActive(true);
    }
    
    private void EventTriggerSet()
    {
        eventTrigger = gameObject.AddComponent<EventTrigger>();
        eventTrigger.triggers = new System.Collections.Generic.List<EventTrigger.Entry>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        
        entry.eventID = EventTriggerType.PointerEnter;
        entry.callback.AddListener((data) => { ShowDetailTime(); });
        eventTrigger.triggers.Add(entry);
        
        entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerExit;
        entry.callback.AddListener((data) => { HideDetailTime(); });
        eventTrigger.triggers.Add(entry);
        
    }
    public void ShowDetailTime()
    {
        detailTime.SetActive(true);
    }
    public void HideDetailTime()
    {
        detailTime.SetActive(false);
    }

    public void DetailTextSet()
    {
        if(detailTime.activeSelf == false) return;
        int minute = (int)fairy.remainingTime / 60;
        int second = (int)fairy.remainingTime % 60;
        timeText.text = string.Format("{0:D2}:{1:D2}", minute, second);
        countText.text = fairy.fairyData.slotCount + " / " + FairyStatusSetting.instance.STR(fairy.fairyData.STR);
    }
}
