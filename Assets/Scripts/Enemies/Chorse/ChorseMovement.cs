using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using Vector2 = UnityEngine.Vector2;

public class ChorseMovement : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed = 10;
    [SerializeField] private Transform player;
    [SerializeField] float detectionRange = 10;
    [SerializeField] float direction;
    [SerializeField] float heading;
    
    [SerializeField] float movement;
    public bool touched = false;
    Rigidbody2D rb;
    public Vector2 distance;

    public float acceleration = 5;
    public float decceleration = 5;
    public bool lookingRight;
    private EnemyHealth enemyHealth;
    int cnt = 0;
    private List<Collider2D> touchingObjects = new List<Collider2D>();

    [SerializeField] private Animator animator;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();
        heading = 1;
    }
    

    // Update is called once per frame
    void Update()
    {
        if (enemyHealth != null && enemyHealth.IsKnockedBack)
        {
            cnt ++;
            Debug.Log("STOPPED" + cnt);
            animator.SetBool("isStunned", true);
            rb.AddForce(rb.velocity.x * -0.3f * Vector2.right);
            return; // skip movement while knocked back
        }
        
        Vector2 playerPosition = player.position;
        Vector2 thisPosition = transform.position;
        distance = playerPosition - thisPosition;
        if(rb.velocity.x > 0 && !lookingRight)
        {
            Flip();
        }
        if(rb.velocity.x < 0 && lookingRight)
        {
            Flip();
        }
        float playerX = playerPosition.x;
        float playerY = playerPosition.y;
        float x = thisPosition.x;
        float y = thisPosition.y;

        if(math.abs(distance.magnitude) <= detectionRange)
        {
            move(distance);
            animator.SetBool("isCharging", true);
        }
        else
        {
            animator.SetBool("isCharging", false);
        }
    }
    public void move(Vector2 distance)
    {
        
        
        direction = Mathf.Sign(distance.x);
        

        heading = Mathf.Sign(rb.velocity.x);

        float accelRate;
        
        if((direction == heading) || (rb.velocity.x == 0))
        {
            animator.SetBool("isAccelerating", true);
            accelRate = acceleration;
            movement = (speed - Mathf.Abs(rb.velocity.x)) * accelRate * direction;
            rb.AddForce(movement * Vector2.right);
        }
        else if(direction != heading)
        {
            animator.SetBool("isAccelerating", false);
            accelRate = decceleration;
            movement = direction * accelRate;
            rb.AddForce(movement * Vector2.right);
            
        }
        Debug.Log(rb.velocity.x);



        // cap max speed
    }
    void Flip()
    {
        // Toggle the bool value
        lookingRight = !lookingRight;

        // Get the current scale
        Vector2 myScale = transform.localScale;

        // Flip the x-axis of the scale
        myScale.x *= -1;

        // Apply the new scale
        transform.localScale = myScale;
    }

    public void Attack() { 

        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        touched = true;
        if (other.CompareTag("Ground")) return;
        if (other.attachedRigidbody == rb) return;
        if(enemyHealth != null)
        {
            enemyHealth.ApplyKnockback(other.transform.position, 2f, 2f);
        }
        if (!touchingObjects.Contains(other))
        {
            touchingObjects.Add(other);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        touched = false;
        touchingObjects.Remove(other);
    }
    
}
    
    

