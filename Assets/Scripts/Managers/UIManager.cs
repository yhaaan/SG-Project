using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("UI")]
    public GameObject CubeUI;
    public GameObject FairyFarmingUI;
    public GameObject ItemInvenUI;
    public GameObject BlessingUI;
    
    private void Awake()
    {
        instance = this;
        CubeUI.SetActive(true);
        FairyFarmingUI.SetActive(true);
        ItemInvenUI.SetActive(true);
        BlessingUI.SetActive(true);
    }

    private void Start()
    {
        CubeUI.SetActive(false);
        FairyFarmingUI.SetActive(false);
        ItemInvenUI.SetActive(false);
        BlessingUI.SetActive(false);
    }
    
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnCubeUI();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            OnBlessingUI();
        }
        
    }

    public void OnCubeUI()
    {
        CubeUI.SetActive(!CubeUI.activeSelf);
        ItemInvenUI.SetActive(!ItemInvenUI.activeSelf);
    }
    public void OnFairyInvenUI(FairyData fairy)
    {
        if (FairyFarmingUI.activeSelf)
        {
            FairyBoxManager.instance.CleanFairyBox();
            FairyFarmingUI.SetActive(false);
            return;
        }
        FairyFarmingUI.SetActive(true);
        FairyBoxManager.instance.SetFairyBox(fairy);
    }
    public void OnBlessingUI()
    {
        BlessingUI.SetActive(!BlessingUI.activeSelf);
        BlessingManager.instance.InitSetting();
    }
    
   
    
}
