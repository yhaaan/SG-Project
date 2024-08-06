using System.Collections.Generic;
using UnityEngine;

public class FairyStatusSetting : MonoBehaviour
{
    public static FairyStatusSetting instance;

    private void Awake()
    {
        instance = this;
    }
    
    public int STR(int level)
    {
        int value = 5; // 기본 슬롯 값
        return value + level; //기본 슬롯 + 레벨
    }
    public float DEX(int level)
    {
        switch (level)
        {
            case 0:
                return 1800f; //30분
            case 1:
                return 1500f; //25분
            case 2:
                return 1260f; //21분
            case 3:
                return 1080f; //18분
            case 4:
                return 960f; //16분
            case 5:
                return 900f; //15분
            case 6:
                return 840f; //14분
            case 7:
                return 780f; //13분
            case 8:
                return 720f; //12분
            case 9:
                return 600f; //10분
            case 10: //테스트용
                return 2f; //3초
        }
        Debug.LogError("DEX_Level Error");
        return 1800f; //30분
    }
    public List<float> INT(int level)
    {
        
        switch (level)
        {
            case 0:
                return probabilitiesINT[0];
            case 1:
                return probabilitiesINT[1];
            case 2:
                return probabilitiesINT[2];
            case 3:
                return probabilitiesINT[3];
            case 4:
                return probabilitiesINT[4];
            case 5:
                return probabilitiesINT[5]; 
            case 6:
                return probabilitiesINT[6]; 
            case 7:
                return probabilitiesINT[7]; 
            case 8:
                return probabilitiesINT[8]; 
            case 9:
                return probabilitiesINT[9]; 
            case 10:
                return probabilitiesINT[10]; 
            default:
                Debug.LogError("INT_Level Error");
                return probabilitiesINT[10]; 
        }
    }
    public List<float> LUK(int level)
    {
        
        switch (level)
        {
            case 0:
                return probabilitiesLUK[0];
            case 1:
                return probabilitiesLUK[1];
            case 2:
                return probabilitiesLUK[2];
            case 3:
                return probabilitiesLUK[3];
            case 4:
                return probabilitiesLUK[4];
            case 5:
                return probabilitiesLUK[5]; 
            case 6:
                return probabilitiesLUK[6]; 
            case 7:
                return probabilitiesLUK[7]; 
            case 8:
                return probabilitiesLUK[8]; 
            case 9:
                return probabilitiesLUK[9]; 
            case 10:
                return probabilitiesLUK[10]; 
            default:
                Debug.LogError("LUK_Level Error");
                return probabilitiesLUK[9]; 
        }
    }
    
    
    public int CostSTR(int level)
    {
        return (level+1)*1000;
    }
    public int CostDEX(int level)
    {
        return (level+1)*1000;
    }
    public int CostINT(int level)
    {
        return (level+1)*1000;
    }
    public int CostLUK(int level)
    {
        return (level+1)*1000;
    }
    
    #region probabilities
    private readonly List<List<float>> probabilitiesINT = new List<List<float>>() {
        new List<float> {1,0,0,0,0},
        new List<float> {0.95f,0.05f,0,0,0},
        new List<float> {0.85f,0.15f,0,0,0},
        new List<float> {0.75f,0.25f,0,0,0},
        new List<float> {0.55f,0.30f,0.15f,0,0},
        new List<float> {0.45f,0.33f,0.20f,0.02f,0},
        new List<float> {0.3f,0.4f,0.25f,0.05f,0},
        new List<float> {0.19f,0.30f,0.40f,0.10f,0.01f},
        new List<float> {0.18f,0.27f,0.32f,0.20f,0.03f},
        new List<float> {0.15f,0.20f,0.25f,0.30f,0.10f},
        new List<float> {0.05f,0.10f,0.20f,0.40f,0.25f}
    };
    private readonly List<List<float>> probabilitiesLUK = new List<List<float>>() {
        new List<float> {1,0,0,0,0},
        new List<float> {0.95f,0.05f,0,0,0},
        new List<float> {0.85f,0.15f,0,0,0},
        new List<float> {0.75f,0.25f,0,0,0},
        new List<float> {0.55f,0.30f,0.15f,0,0},
        new List<float> {0.45f,0.33f,0.20f,0.02f,0},
        new List<float> {0.3f,0.4f,0.25f,0.05f,0},
        new List<float> {0.19f,0.30f,0.40f,0.10f,0.01f},
        new List<float> {0.18f,0.27f,0.32f,0.20f,0.03f},
        new List<float> {0.15f,0.20f,0.25f,0.30f,0.10f},
        new List<float> {0.05f,0.10f,0.20f,0.40f,0.25f}
    };
    #endregion
}
