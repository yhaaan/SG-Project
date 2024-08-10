using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;



[Serializable]
public class Dialogue
{
    public string name;
    [TextArea] 
    public string[] texts;
    public UnityEvent[] events;
    public int[] nextIndex;
}

public class npc : MonoBehaviour
{  
    [SerializeField]
    private Dialogue[] dialogues;
    public int dialogueIndex;
    public string NPC_name;
    public Sprite NPC_sprite;
    
    
    public Dialogue GetDialogue() // 현재 상태에 따라 대사를 DialogueManager에게 리턴함
    {
        return dialogues[dialogueIndex];
    }

    public void SetIndex(int index)
    {
        dialogueIndex = index;
    }
}
