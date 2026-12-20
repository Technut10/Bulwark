using System;
using UnityEngine;

public class ShieldBarrier : MonoBehaviour
{
    public bool IsUp { get; private set; }

    /// <summary>Raised when the shield drops, whether it timed out or was destroyed.</summary>
    public event Action Lowered;

    private PolarityShieldData data;
    private GameObject shieldOwner; // Bulwark
    private float currentHealth;
    private float timeUp;   // seconds since it was raised. Used to determine if projectiles are reflected or blocked.

    public void Raise(PolarityShieldData shieldData, GameObject owner)
    {
       

        // TODO 1: Store the data and the owner. Refill currentHealth to the
        //         data's maxHealth, and reset timeUp to zero.
        
        data = shieldData;
        shieldOwner = owner;
        currentHealth = data.maxHealth;
        timeUp = 0f;

        // TODO 2: Set IsUp to true and turn this GameObject on.
        gameObject.SetActive(true);
        IsUp = true;

    }

    private void Update()
    {
        // TODO 3: Count timeUp UP by the frame time.
        //         When it reaches the data's duration, call Lower().
        timeUp += Time.deltaTime;
        if(timeUp >= data.duration)
        {
            Lower();
        }
        
    }

    /// <summary>Called by a Projectile when it hits this barrier.</summary>
    public void HandleProjectile(Projectile projectile)
    {
        if (!IsUp) return;

        // TODO 4: If timeUp is still inside the reflect window, reflect it:
        //         aim it back at whoever fired it, make shieldOwner the new owner,
        //         and leave the method.
        if (timeUp <= data.reflectWindow)
        {
            Vector3 reflectDirection;
            
            if (projectile.Owner != null)
            {
                Vector3 shooterChest = projectile.Owner.transform.position + Vector3.up * 1f;
                reflectDirection = shooterChest - projectile.transform.position;
            }
            else
            {
                // Shooter is gone: send it straight back the way it came.
                reflectDirection = -projectile.transform.forward;
            }
            projectile.Reflect(reflectDirection, shieldOwner);
            return;

        }
       
            // TODO 5: Otherwise, block it: take its damage, then destroy the projectile.
            TakeDamage( projectile.Damage);
            Destroy(projectile.gameObject);
        

    }

    private void TakeDamage(float amount)
    {
        // TODO 6: Subtract from currentHealth. If it reaches zero, Lower().
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Lower();
        }

    }

    private void Lower()
    {
        IsUp = false;
        gameObject.SetActive(false);
        Lowered?.Invoke();
    }
}
