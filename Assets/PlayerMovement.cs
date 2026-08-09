using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating; // 1. Import the New Input System namespace

public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    public float moveSpeed = 5f;
    private float moveInput;
    public float jumpForce = 7f;
    private bool isGrounded = true;

    void OnCollisionEnter2D(Collision2D collision)
    {
        isGrounded = true; // Player touched the ground 🟢
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false; // Player left the ground 🔴
    }

    void OnMove(InputValue value)
    {
        Vector2 moveVector = value.Get<Vector2>();
        moveInput = moveVector.x; // Gives -1 for Left, 1 for Right, and 0 for None ⬅️➡️
        if (moveInput > 0)
        {
            sr.flipX = false;
        }
        else if (moveInput < 0)
        {
            sr.flipX = true;
        }
    }
    
    void OnJump()
    {   
        if(isGrounded){
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Preserve vertical physics speed while setting horizontal speed
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        anim.SetBool("isMoving", moveInput != 0);
        anim.SetBool("isJumping", !isGrounded);
    }
    
}