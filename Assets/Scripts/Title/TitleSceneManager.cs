using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleSceneManager : MonoBehaviour
{
    public DOTweenAnimation fade;
    void Awake()
    {
        // 1980x1080 해상도로 설정하고, 전체 화면 모드를 false로 설정합니다.
        Screen.SetResolution(960, 540, false);
        
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            //transform.GetComponent<AudioSource>().Play();
            fade.gameObject.SetActive(true);
            Debug.Log("F키 눌림");
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene"); 
    }
    
    public void DataAllDelete()
    {
        PlayerPrefs.DeleteAll();
    }
    
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                
                Application.Quit();
#endif
    }
    
}