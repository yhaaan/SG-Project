using System;
using Unity.Properties;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [Header("TEST")] 
    public bool StopSave = false;
    public bool StopPlayer = false;
    public bool StopTalk = false;
    public int gold;
    public int savedTime;
    
    private void Awake()
    {
        instance = this;
        
    }

    private void Start()
    {
        if(StopSave) return;
        SaveDataManager.instance.LoadData();
    }

    public void GetGold(int amount)
    {
        this.gold += amount;
    }
    private void Update()
    {
        
    }
}
