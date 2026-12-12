using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{

    Animator animator;
    public float speed;
    Rigidbody2D rb;
    Vector3 input;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
        input = InputSystem.actions["Move"].ReadValue<Vector2>().normalized;
        rb = GetComponent<Rigidbody2D>();
        rb.MovePosition(transform.position + input*speed*Time.deltaTime*80 );
        if(input.x > 0)
        {
            gameObject.GetComponent<SpriteRenderer>().flipX = false;
            animator.SetFloat("MoveDirection", 3);
        }
        else if (input.x < 0)
        {
            gameObject.GetComponent<SpriteRenderer>().flipX = true;
            animator.SetFloat("MoveDirection", 3);
        }
        else if(input.y > 0)
        {
            animator.SetFloat("MoveDirection", 2);
        }
        else if( input.y < 0)
        {
            animator.SetFloat("MoveDirection", 1);
        }
        else
        {
            animator.SetFloat("MoveDirection", 0);
        }
    }
}
