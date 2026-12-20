using System.ComponentModel;
using UnityEngine;

[CreateAssetMenu(fileName = "PolarityShield", menuName = "Bulwark/Abilities/Polarity Shield")]
public class PolarityShieldData : AbilityData
{
    [Header("Barrier")]
    [Min(0.1f)] public float duration = 3f;
    [Min(1f)] public float maxHealth = 300f;

    [Header("Polarity Window")]
    [Tooltip("Seconds after the raising when projectiles are relected instead of blocked.")]
    [Min(0f)] public float reflectWindow = 0.4f;

    private void Reset()
    {
        displayName = "Polarity Shield";
        description = "A barrier that blocks damage. Projectiles that hit it right after it's raised are reflected back at the enemy.";
        cooldown = 8f;
    }
}
