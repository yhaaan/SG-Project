using System;
using System.Collections;
using Unity.Properties;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [Header("TEST")] 
    public bool TestMode = false;
    public int TestCount = 0;
    public bool StopSave = false;

    public bool SpeedMode = false;
    
    
    public bool StopPlayer = false;
    public bool StopTalk = false;
    public int gold;
    public int displayGold;
    public int savedTime;
    
    private void Awake()
    {
        instance = this;
        
    }

    public void QuitGame()
    {
        SaveDataManager.instance.SaveData();
        Application.Quit();
    }
    public void ResetAllData()
    {
        SaveDataManager.instance.DeleteData();
        StopSave = true;
        Application.Quit();
    }

    public void TitleScene()
    {
        SaveDataManager.instance.SaveData();
        SceneManager.LoadScene("TitleScene");
    }
    
    public void OnApplicationQuit() //게임 종료시 자동 저장
    {
        if(StopSave) return; //개발용 변수
        SaveDataManager.instance.SaveData();
    }

    private void Start()
    {
        SaveDataManager.instance.LoadData();
        displayGold = gold;
        ItemManager.instance.SetRequireCount();
    }

    private void LateUpdate()
    {
        if(Input.GetKeyDown(KeyCode.G))
        {
            TestCount = 1;
        }
        if(Input.GetKeyDown(KeyCode.L) && TestCount == 1)
        {
            TestCount = 2;
        }
        if(Input.GetKeyDown(KeyCode.E) && TestCount == 2)
        {
            TestCount = 3;
        }
        if(Input.GetKeyDown(KeyCode.S) && TestCount == 3)
        {
            TestCount = 4;
        }
        if(Input.GetKeyDown(KeyCode.U) && TestCount == 4)
        {
            GetGold(100000);
        }
    }

    public void GetGold(int gold)
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Gold);
        StartCoroutine(GoldUp(gold));
    }
    public void PayGold(int gold)
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Gold);
        StartCoroutine(GoldDown(gold));
    }
    
    IEnumerator GoldUp(int amount)
    {
        gold += amount;
        if(gold > 999999999) gold = 999999999;
        int dGold = gold - displayGold;

        int div;
        if (amount >  99999999) div = 1000000;
        else if (amount > 999999) div = 10000;
        else if (amount > 99999) div = 1000;
        else if (amount > 9999) div = 100;
        else div = 100;
        
        
        for(int i=0; i<dGold/div ; i++)
        {
            displayGold += div;
            yield return new WaitForSeconds(0.001f);
            if(displayGold >= gold) break;
        }
        displayGold = gold;
    }
    
    IEnumerator GoldDown(int amount)
    {
        gold -= amount;
        if(gold < 0) gold = 0;
        int dGold = displayGold - gold;
        int div;
        if (amount > 99999999) div = 1000000;
        else if (amount > 999999) div = 10000;
        else if (amount > 99999) div = 1000;
        else if (amount > 9999) div = 100;
        else div = 100;
        for(int i=0; i<dGold/div ; i++)
        {
            displayGold -= div;
            yield return new WaitForSeconds(0.001f);
            if(displayGold <= gold) break;
        }
        displayGold = gold;
    }
}
