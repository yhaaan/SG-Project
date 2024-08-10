using System;
using Unity.Properties;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public bool StopPlayer = false;
    public int gold;
    
    private void Awake()
    {
        instance = this;
    }
    
    
    private void Update()
    {
        
    }
}
