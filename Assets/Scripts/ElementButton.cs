using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ElementButton : MonoBehaviour
{
    public FairyTypes fairyType;
    private bool isLocked;
    private EventTrigger eventTrigger;
    private void Start()
    {
        FairyManager.instance.UnlockFairyEvent += SetBtnStatus;
        SetBtnStatus((int)fairyType);
        EventTriggerSet();

    }

    private void OnEnable()
    {
        //SetBtnStatus((int)fairyType);
    }

    private void EventTriggerSet()
    {
        eventTrigger = gameObject.AddComponent<EventTrigger>();
        eventTrigger.triggers = new System.Collections.Generic.List<EventTrigger.Entry>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        
        entry.eventID = EventTriggerType.PointerEnter;
        entry.callback.AddListener((data) => { PointerEnter(); });
        eventTrigger.triggers.Add(entry);
        
        entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerExit;
        entry.callback.AddListener((data) => { PointerExit(); });
        eventTrigger.triggers.Add(entry);
        
    }

    public void SetBtnStatus(int fairy)
    {
        if (fairy == (int)fairyType)
        {
            if (FairyManager.instance.fairyDatas[(int)fairyType].Locked)
            {
                
                GetComponent<Image>().sprite = FairyManager.instance.fairySprites[3];
                GetComponent<Button>().interactable = false;
                isLocked = true;
                return;
            }
            GetComponent<Image>().sprite = FairyManager.instance.fairySprites[(int)fairyType];
            GetComponent<Button>().interactable = true;
            isLocked = false;
        }
    }
    
    

    public void PointerEnter()
    {
        if(isLocked) return;
        GetComponent<Image>().sprite = FairyManager.instance.fairyOverSprites[(int)fairyType];
    }

    public void PointerExit()
    {
        if(isLocked) return;
        GetComponent<Image>().sprite = FairyManager.instance.fairySprites[(int)fairyType];
    }
}
