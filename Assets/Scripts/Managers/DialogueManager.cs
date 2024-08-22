using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine.UI;
using Random = UnityEngine.Random;


public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;
    //굳이 따지면 나중에 UIdisplayManager로 변경해야하는 부분 ?
    public GameObject KeyboardUI;
    
    public bool isTalking = false;
    public bool lockNextTalk = false;
    public GameObject dialogueBox;
    [SerializeField]
    private Button yesButton;
    [SerializeField]
    private Button noButton;
    [SerializeField]
    private Text dialogueText;
    [SerializeField]
    private Text nameText;
    private Image npcSprite;
    private GameObject nextIcon;

    [SerializeField] 
    private Dialogue dialogue;
    public int index;
    
    [SerializeField]
    private string[] texts;
    public bool canNextTalk = false;

    public GameObject currentNPC;
    private void Awake()
    {
        instance = this;
        
    }
    private void Start()
    {
        
        dialogueBox.SetActive(false);
        dialogueText.text = "";
        dialogueText = dialogueBox.transform.Find("DialogueText").GetComponent<Text>();
        nameText = dialogueBox.transform.Find("NameText").GetComponent<Text>();
        npcSprite = dialogueBox.transform.Find("Sprite").GetComponent<Image>();
        yesButton = dialogueBox.transform.Find("YesButton").GetComponent<Button>();
        noButton = dialogueBox.transform.Find("NoButton").GetComponent<Button>();
        nextIcon = dialogueBox.transform.Find("NextIcon").gameObject;
        yesButton.gameObject.SetActive(false);
        noButton.gameObject.SetActive(false);
    }
    public void StartTalk(npc npc)
    {
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Talk);
        if (isTalking) //대화 중에 f 누를 시 
        {
           
            NextTalk();
            return;
        }
        //첫 대화 세팅
        GameManager.instance.StopPlayer = true;  // 1. 플레이어 멈춤
        dialogueBox.SetActive(true);   // 2. 대화창 활성화
        isTalking = true;              // 3. 대화중 상태로 변경
        dialogue = npc.GetDialogue(); // 4. Dialogue class 가져오기
        nameText.text = npc.NPC_name; // 5. NPC 이름 설정
        npcSprite.sprite = npc.NPC_sprite; // 6. NPC 이미지 설정
        SetIndex(0); // 7. 대화 인덱스 설정
        texts = dialogue.texts;             // 8. 대화 내용 설정
        Talking(index);               // 9. 대화 출력
    }
    public void NextTalk()
    {
        
        if(!canNextTalk) //대사 출력 안끝나면 못 넘어감
            return;
        if(index == -1) //대화 끝
        {
            EndTalk();
            return;
        }
        Talking(index);
        canNextTalk = false;
    }
    public void EndTalk()
    {
        GameManager.instance.StopPlayer = false;    // 1. 플레이어 움직임
        dialogueText.text = "";         // 2. 대화창 초기화
        dialogueBox.SetActive(false);   // 3. 대화창 비활성화
        canNextTalk = false;            // 4. 대화 진행 가능 상태 초기화
        isTalking = false;               // 5. 대화 종료
        lockNextTalk = false;
    }
    private void Talking(int idx)
    {
        
        nextIcon.SetActive(false);
        dialogueText.text = "";
        dialogueText.DOText(texts[idx], 0.2f).onComplete = () =>
        {
            if(lockNextTalk)
                return;
            canNextTalk = true;
            nextIcon.SetActive(true);
        };
        //Typing
        SetIndex(dialogue.nextIndex[index]); //다음 대화 인덱스 설정
        if(dialogue.events.Length > idx)
            dialogue.events[idx]?.Invoke(); //이벤트 발생
    }
    public void DisplayKeyboardUI(GameObject npc, bool isDisplay)
    {
        KeyboardUI.SetActive(isDisplay);
        KeyboardUI.transform.position = npc.transform.position + new Vector3(0, 1, 0);
    }

    public void SetChoiceButton(string yesText, string noText)
    {
        yesButton.gameObject.SetActive(true);
        noButton.gameObject.SetActive(true);
        yesButton.transform.GetComponentInChildren<Text>().text = yesText;
        noButton.transform.GetComponentInChildren<Text>().text = noText;
        LockNextTalk();
    }
    
    public void LockNextTalk()
    {
        lockNextTalk = true;
    }
    public void YesBtnEvent(int num)
    {
        yesButton.onClick.RemoveAllListeners();
        yesButton.onClick.AddListener(() =>
        {
            Debug.Log("YesBtnEvent");
            yesButton.gameObject.SetActive(false);
            noButton.gameObject.SetActive(false);
            SetIndex(num);
            canNextTalk = true;
            lockNextTalk = false;
            NextTalk();
            
        });
    }
    public void NoBtnEvent(int num)
    {
        noButton.onClick.RemoveAllListeners();
        noButton.onClick.AddListener(() =>
        {
            Debug.Log("nsBtnEvent");
            yesButton.gameObject.SetActive(false);
            noButton.gameObject.SetActive(false);
            SetIndex(num);
            canNextTalk = true;
            lockNextTalk = false;
            NextTalk();
        });
    }
    
    
    public void SetIndex(int num)
    {
        index = num;
    }
    
}
