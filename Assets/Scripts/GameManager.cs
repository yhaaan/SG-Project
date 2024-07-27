using System;
using Unity.Properties;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [Header("UI")]
    public GameObject CubeUI;
    private void Awake()
    {
        instance = this;
    }
    
    private void Start()
    {
        CubeUI.SetActive(false);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CubeUI.activeSelf)
            {
                CubeUI.SetActive(false);
            }
            else
            {
                CubeUI.SetActive(true);
            }
        }
    }
}
