using System;
using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    [SerializeField] protected string ignoreTag;
    [SerializeField] protected string[] otherIgnoreTags;
    
    public delegate void damageTaken(DamageProperties damageProperties);
    public event damageTaken OnDamageTaken;
    public delegate void healed(int healAmt);
    public event healed OnHeal;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (CollidingWithIgnored(other)) return;
        
        if (other.TryGetComponent<Hitbox>(out Hitbox hitbox))
        {
            DamageProperties dmgProps = hitbox.DamageProperties;
            // Add incoming damage direction
            DamageProperties damageProperties = new DamageProperties
            {
                amount = dmgProps.amount,
                cameraShakeProperties = dmgProps.cameraShakeProperties,
                direction = (transform.position - other.transform.position).normalized,
                knockBackForce = dmgProps.knockBackForce,
                effect = dmgProps.effect,
                hitSound = dmgProps.hitSound,
            };
            OnDamageTaken?.Invoke(damageProperties);
        }

        if (other.TryGetComponent<Healbox>(out Healbox healbox))
        {
            OnHeal?.Invoke(healbox.healAmt);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (CollidingWithIgnored(other)) return;
        
        if (other.TryGetComponent<Hitbox>(out Hitbox hitbox))
        {
            OnDamageTaken?.Invoke(hitbox.DamageProperties);
        }

        if (other.TryGetComponent<Healbox>(out Healbox healbox))
        {
            OnHeal?.Invoke(healbox.healAmt);
        }
    }

    public void Stomped(DamageProperties damageProperties)
    {
        OnDamageTaken?.Invoke(damageProperties);
    }

    private bool CollidingWithIgnored(Collider2D collider)
    {
        if (ignoreTag != "" && collider.CompareTag(ignoreTag)) return true;

        foreach (string otherIgnoreTag in otherIgnoreTags)
        {
            if (collider.CompareTag(otherIgnoreTag)) return true;
        }
        
        return false;
    }
}
