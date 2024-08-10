using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Animations;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed;
    private Vector2 inputVec;
    private Animator animator;
    
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameManager.instance.StopPlayer)
            return;
        Move();
        if (inputVec == Vector2.zero)
        {
            animator.SetBool("IsMoving", false);
            return;   
        }
        animator.SetBool("IsMoving", true);
        if (inputVec.y < 0)
            animator.SetInteger("Direction", 2); //남
        else if (inputVec.y > 0)
            animator.SetInteger("Direction", 3); //북
        else if (inputVec.x > 0)
            animator.SetInteger("Direction", 0); //동 
        else if (inputVec.x < 0)
            animator.SetInteger("Direction", 1); //서
        

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("NPC"))
        {
            GameObject interactionObject = other.transform.gameObject;
            DialogueManager.instance.currentNPC = interactionObject;
            DialogueManager.instance.DisplayKeyboardUI(interactionObject,true);
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("NPC"))
        {
            
            DialogueManager.instance.DisplayKeyboardUI(DialogueManager.instance.currentNPC,false);
            DialogueManager.instance.currentNPC = null;

        }
    }
    public void OnTalk()
    {
        if (DialogueManager.instance.currentNPC != null){
            DialogueManager.instance.StartTalk(DialogueManager.instance.currentNPC.GetComponent<npc>());
        }
        /*
        else if(DialogueManager.instance.isTalking)
        {
            DialogueManager.instance.NextTalk();
        }
        */
    }
    void OnMove(InputValue value)
    {
        inputVec = value.Get<Vector2>();
    }
    void Move()
    {
        transform.position += new Vector3(inputVec.x, inputVec.y, 0) * speed * Time.deltaTime;
    }
    
    
}
