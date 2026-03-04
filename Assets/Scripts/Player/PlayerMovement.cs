using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.UIElements;


public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D rb;
    [Header("movement")]
    private float moveInput;
    public float moveSpeed;
    public float acceleration;
    public float decceleration;
    public float velPower;
    private bool lookingRight = true;
    [Header("jump")]
    [SerializeField] private bool grounded;
    [SerializeField] private float jumpPower = 5f;
    [SerializeField] private float jumpTime = 0.5f;
    [Header("animation")]
    [SerializeField] private Animator animator; 
    private bool isJumping;
    private bool isFalling;
    private float jumpTimeCounter;
    private bool jumpInputReleased;
    [SerializeField] private int jumpCounter = 0;
    public float jumpCutMultiplier = 0.5f;
    public float fallGraityMultiplier = 1.3f;
    public float gravityScale = 1f;

    //timers
    public float LastOnGroundTime { get; private set; }
    public float LastPressedJumpTime { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = Input.GetAxis("Horizontal");
        if(moveInput != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
        if (Input.GetButtonDown("Jump"))
        {
            if (jumpCounter <= 1)
            {
                rb.gravityScale = gravityScale;
                Jump();
            }
			
        } else if (Input.GetButtonUp("Jump"))
        {
            OnJumpUp();
        }
        
        if(rb.velocity.y < 0)
        {
            if(jumpCounter == 1)
            {
                rb.gravityScale = gravityScale * fallGraityMultiplier;
            } else if (jumpCounter == 2){
                rb.gravityScale = gravityScale * fallGraityMultiplier;
            }
            
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            Dash();
        }
        
    }
    void FixedUpdate()
    {
        Move();
        animator.SetFloat("yVelocity", rb.velocity.y);
    }
    private void Move()
    {
        float targetSpeed = moveInput * moveSpeed;
        if(moveInput > 0 && !lookingRight)
        {
            Flip();
        }
        if(moveInput < 0 && lookingRight)
        {
            Flip();
        }
        float speedDif = targetSpeed - rb.velocity.x;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : decceleration;
        float movement = Mathf.Pow(Mathf.Abs(speedDif) * accelRate, velPower) * Mathf.Sign(speedDif);
        rb.AddForce(movement * Vector2.right);


    }
    private void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, 0f); 
        rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        isJumping = true;
        jumpCounter += 1;
        
    
    }

    public void OnJumpUp()
    {
        if (rb.velocity.y > 0 && isJumping)
        {
            rb.AddForce(Vector2.down * rb.velocity.y * (1- jumpCutMultiplier), ForceMode2D.Impulse);
        }
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            grounded = true;
            isJumping = false;
            jumpCounter = 0;
            rb.gravityScale = gravityScale;
            
            animator.SetBool("isGrounded", true);
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            grounded = false;
            animator.SetTrigger("jumpTrigger");
            animator.SetBool("isGrounded", false);
        }
    }

    private void Dash()
    {
        rb.AddForce(new Vector2(moveInput * 10, 0));
    }

    void Flip()
{
    // Toggle the bool value
    lookingRight = !lookingRight;

    // Get the current scale
    Vector3 myScale = transform.localScale;

    // Flip the x-axis of the scale
    myScale.x *= -1;

    // Apply the new scale
    transform.localScale = myScale;
}

}
