using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public int MAX_HEALTH = 100000000;
    public int health = 100;
    [SerializeField] private string shaderColor = "_ChorseColor";
    [SerializeField] private Gradient colorGradient;
    private SpriteRenderer sr;
    private float targetColor;
    private Color currentColor;
    public Color newColor = Color.red;
    Material mat;
    public bool IsKnockedBack { get; private set; }
    [SerializeField]private float knockbackTimer;
    [SerializeField] private float knockbackDuration = 0.3f;
    
    private float colorDmg = 4f;
    public Rigidbody2D rb;

    private bool hasColor = false;
    // Start is called before the first frame update
    void Start()
    {
        health = MAX_HEALTH;
        sr = GetComponent<SpriteRenderer>();
        mat = sr.material;
        mat.SetColor(shaderColor, newColor);
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(IsKnockedBack)
        {
            knockbackTimer -= 0.01f;
        }
        if(knockbackTimer <= 0)
        {
            IsKnockedBack = false;
        }
        
    }

    
    
    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Cannot have negative damage");
        }
        if((health + amount) > MAX_HEALTH)
        {
            this.health = MAX_HEALTH;
        }
        else
        {
            this.health += amount;  
        }

    }

    private void Die()
    {
        Debug.Log("im dead");
        Destroy(gameObject);
    }

    public void Damage(int damageAmount, Color addedColor)
    {
        
            
        if((health < 0) || (damageAmount > health))
        {
            Die();
        }



        if (hasColor)
        {
            
            
            damageAmount += (int)(damageAmount * OKLAB.Dif(currentColor, addedColor));
            this.health -= damageAmount;
            currentColor = OKLAB.Mix(currentColor, addedColor);
            
        }
        else
        {
            this.health -= damageAmount;
            currentColor = addedColor;
            hasColor = true; 
        }
        Debug.Log("i am hit " + damageAmount);

        mat.SetColor("_ChorseColor", currentColor);
        
        
        
        
    }

    public void ApplyKnockback(Vector2 sourcePosition, float strength, float upwardBoost)
    {
        if (IsKnockedBack)
        {
            
        }
        else
        {
            rb.velocity = Vector2.zero;
            Vector2 knockDirection = (transform.position - (Vector3)sourcePosition).normalized;

            // Optional: add upward bias so you don't get ground-stuck knockback
            knockDirection.y = Mathf.Max(knockDirection.y, 0.2f);

            Vector2 force = knockDirection * strength;
            force.y += upwardBoost;
            knockbackTimer = knockbackDuration;
            IsKnockedBack = true;
            rb.AddForce(force, ForceMode2D.Impulse);
            
        }

    }
    
}
