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
        //스피드 모드를 위한 코드
        if (GameManager.instance.SpeedMode)
        {
            switch (level)
            {
                case 0:
                    return 180f; //3분
                case 1:
                    return 180f; //3분
                case 2:
                    return 120f; //2분
                case 3:
                    return 120f; //2분
                case 4:
                    return 60f; //1분 
                case 5:
                    return 30f; //30초
                case 6:
                    return 20f; //20초
                case 7:
                    return 10f; //10초 
                case 8:
                    return 9f; //9초
                case 9:
                    return 8f; //8초
                case 10: 
                    return 7f; //5초
                
            }
        }
        switch (level)
        {
            case 0:
                return 1800f; //30분
            case 1:
                return 1740f; //29분
            case 2:
                return 1680f; //28분
            case 3:
                return 1620f; //27분
            case 4:
                return 1560f; //26분 초보 주차  
            case 5:
                return 1440f; //24분
            case 6:
                return 1320f; //22분
            case 7:
                return 1200f; //20분 중급 주차 
            case 8:
                return 1080f; //18분
            case 9:
                return 960f; //16분
            case 10: 
                return 600f; //10분 고수 주차
            case 11:
                return 2f;//테스트용
        }
        Debug.LogError("DEX_Level Error");
        return 18000f; //300분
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
        switch (level)
        {
            case 0:
                return 2000;
            case 1:
                return 5000;
            case 2:
                return 7000;
            case 3:
                return 10000;
            case 4:
                return 11000;
            case 5:
                return 13000; 
            case 6:
                return 16000;
            case 7:
                return 20000; 
            case 8:
                return 25000; //여기까지 109,000골드
            case 9:
                return 99999; 
            case 10: //10 -> 11 존재 x 
                return 1;
            default:
                return 10000; 
        }
    }
    public int CostDEX(int level)
    {
        switch (level)
        {
            case 0:
                return 2000;
            case 1:
                return 3000;
            case 2:
                return 4000;
            case 3:
                return 5000;
            case 4:
                return 20000;
            case 5:
                return 40000; 
            case 6:
                return 60000;
            case 7:
                return 100000; 
            case 8:
                return 200000; //여기까지 434,000골드 
            case 9:
                return 999999; 
            case 10: //존재하지 않음 10->11 이기 때문 
                return 999999;
            default:
                return 10000; 
        }
    }
    public int CostINT(int level)
    {
        switch (level)
        {
            case 0:
                return 2000;
            case 1:
                return 5000;
            case 2:
                return 10000;
            case 3:
                return 15000;
            case 4:
                return 50000;
            case 5:
                return 70000; 
            case 6:
                return 100000;
            case 7:
                return 110000; 
            case 8:
                return 120000; //여기까지 482,000골드 
            case 9:
                return 999999; 
            case 10: //존재하지 않음 10->11 이기 때문 
                return 999999;
            default:
                return 10000; 
        }
    }
    public int CostLUK(int level)
    {
        switch (level)
        {
            case 0:
                return 2000;
            case 1:
                return 3000;
            case 2:
                return 4000;
            case 3:
                return 5000;
            case 4:
                return 15000;
            case 5:
                return 20000; 
            case 6:
                return 25000;
            case 7:
                return 90000; 
            case 8:
                return 100000; //여기까지 264,000골드 
            case 9:
                return 999999; 
            case 10: //존재하지 않음 10->11 이기 때문 
                return 999999;
            default:
                return 10000; 
        }
    }
    
    #region probabilities
    private readonly List<List<float>> probabilitiesINT = new List<List<float>>() {
        new List<float> {1,0,0,0,0},
        new List<float> {0.95f,0.05f,0,0,0},
        new List<float> {0.85f,0.15f,0,0,0},
        new List<float> {0.75f,0.25f,0,0,0},
        new List<float> {0.55f,0.30f,0.15f,0,0}, //4 초보 주차 
        new List<float> {0.45f,0.33f,0.20f,0.02f,0},
        new List<float> {0.3f,0.4f,0.25f,0.05f,0},
        new List<float> {0.19f,0.30f,0.40f,0.10f,0.01f}, // 7 중급 주차
        new List<float> {0.15f,0.27f,0.35f,0.20f,0.03f},
        new List<float> {0.15f,0.20f,0.25f,0.35f,0.05f},
        new List<float> {0.05f,0.15f,0.30f,0.40f,0.10f} //10 고수 주차
    };
    private readonly List<List<float>> probabilitiesLUK = new List<List<float>>() {
        new List<float> {1,0,0,0,0}, //0
        new List<float> {0.85f,0.15f,0,0,0}, //1
        new List<float> {0.75f,0.25f,0,0,0},//2
        new List<float> {0.65f,0.35f,0,0,0},//3
        new List<float> {0.50f,0.35f,0.15f,0,0},//4 초보 주차
        new List<float> {0.45f,0.33f,0.20f,0.02f,0},//5
        new List<float> {0.30f,0.4f,0.25f,0.05f,0},//6
        new List<float> {0.17f,0.30f,0.40f,0.10f,0.03f},//7 중급 주차
        new List<float> {0.16f,0.25f,0.32f,0.20f,0.07f},//8
        new List<float> {0.15f,0.20f,0.25f,0.30f,0.10f},//9
        new List<float> {0.00f,0.10f,0.20f,0.40f,0.30f}//10 고수 주차
    };
    #endregion
}
