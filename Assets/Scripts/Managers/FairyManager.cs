using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FairyManager : MonoBehaviour
{ 
    public static FairyManager instance;
    [Header("FairyData")]
    public FairyData[] fairyDatas;
    public FairyFarming[] fairyFarmings;
    
    
    public Sprite[] fairySprites;
    public Sprite[] fairyOverSprites;
    
    public delegate void UnlockFairyDelegate(int fairy);
    public event UnlockFairyDelegate UnlockFairyEvent;
    private void Awake()
    {
        instance = this;
    }
    
    public void StartFarming(FairyData fairyData)
    {
        fairyFarmings[(int)fairyData.FairyType].StartFarming();
    }

    
    public void UnlockFairys(int fairy)
    {
        fairyDatas[fairy].Locked = false;
        fairyFarmings[fairy].StartFarming();
        FairyBtnUnlock(fairy);
    }

    public void FairyBtnUnlock(int fairy)
    {
        UnlockFairyEvent?.Invoke(fairy);
    }
    
    
   
    
    
    
    
}
