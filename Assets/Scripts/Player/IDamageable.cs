using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageable
{
    public void Damage(int damageAmount, Color addedColor);
    public void ApplyKnockback(Vector2 sourcePosition, float strength, float upward);
}
