using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed;
    private Vector2 inputVec;

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
    }

    void OnMove(InputValue value)
    {
        inputVec = value.Get<Vector2>();
    }
    void Move()
    {
        transform.position += new Vector3(inputVec.x, inputVec.y, 0) * speed * Time.fixedDeltaTime;
    }
    
}
