using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private GameObject attackArea = default;
    private bool attacking = false;
    private float attackCounter = 0.0f;
    private float coolDown = 0.5f;
    public GameObject attackPoint;
    public float radius;
    public LayerMask enemies;
    public int attackDamage = 10;
    public float weaponColor;
    public ColorPicker colorPicker;
    public ColorWheel colorWheel;
    public PlayerColor playerColor;
    public Color okColor;
    public Color currentColor;
    

    // Start is called before the first frame update
    void Start()
    {
        weaponColor = 0;
        okColor = Color.red;
        colorPicker.setColor(okColor);
        currentColor = okColor;
        playerColor = GetComponent<PlayerColor>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && (attackCounter >= coolDown))
        {
            Attack();
        }

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            switchColor(1);
            
        }
        if(Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            switchColor(-1);
        }
        if(attackCounter <= (coolDown+1))
        {
            Debug.Log(attackCounter);
            attackCounter += Time.deltaTime;
        }
        

        
    }

    private void Attack()
    {
        attackCounter = 0.0f;
        Collider2D[] enemy = Physics2D.OverlapCircleAll(attackPoint.transform.position, radius, enemies);
        
        foreach (Collider2D enemyGameObject in enemy)
        {

            IDamageable iDamageable = enemyGameObject.GetComponent<IDamageable>();
            if(iDamageable != null)
            {
                iDamageable.Damage(attackDamage, currentColor);
                iDamageable.ApplyKnockback(transform.position, attackDamage/3f, 1.2f);
            }
            
        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.transform.position, radius);
    }


    private void switchColor(int ud)
    {
        
        weaponColor +=  10f * ud;
        if(weaponColor < 0)
        {
            weaponColor += 360;
        }
        weaponColor %= 360;
        currentColor = OKLAB.OK(okColor, weaponColor);
        
        colorWheel.rotateWheel(weaponColor);
        
        colorPicker.setColor(currentColor);
        
        playerColor.setColor(currentColor);
        
    }

}
