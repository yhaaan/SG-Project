using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class GuidePage
{
    public string name;
    public GameObject guide;
    public GameObject[] page;
}
public class GuideLine : MonoBehaviour
{
   public GuidePage[] guidePages;
   private GuidePage currentGuide;
   public int pageIndex;
   public GameObject nextBtn;

   public void OnGuide(int index)
   {
       AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
       GameManager.instance.StopPlayer = true;
       gameObject.SetActive(true);
       pageIndex = 0;
       currentGuide = guidePages[index];
       currentGuide.guide.SetActive(true);
       nextBtn.SetActive(true);
       OnPage(pageIndex++);
   }
   private void OnPage(int index)
   {
       AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
       for (int i = 0; i < currentGuide.page.Length; i++)
       {
           currentGuide.page[i].SetActive(false);
       }
       currentGuide.page[index].SetActive(true);
   }
   
   public void NextBtn()
   {
       AudioManager.instance.PlaySfx(AudioManager.Sfx.Click);
       if (pageIndex >= currentGuide.page.Length)
       {
           currentGuide.guide.SetActive(false);
           currentGuide = null;
           nextBtn.SetActive(false);
              GameManager.instance.StopPlayer = false;
           return;
       }
       OnPage(pageIndex++);
   }
}
