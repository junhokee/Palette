using System.Collections;
using System.Collections.Generic;
using System.Runtime;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    private int MAX_HEALTH = 100;
    private int health = 100;
    // Start is called before the first frame update
    void Start()
    {
        health = MAX_HEALTH;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void takeDamage(int amount)
    {
        if (amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Cannot have negative damage");
        }

        if(health <= 0)
        {
            Die();
        }

        this.health -= amount;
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
}
