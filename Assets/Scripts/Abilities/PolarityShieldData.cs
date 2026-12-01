using UnityEngine;

[CreateAssetMenu(fileName = "PolarityShield", menuName = "Bulwark/Abilities/Polarity Shield")]
public class PolarityShieldData : MonoBehaviour
{
    [Header("Barrier")]
    [Min(0.1f)] public float duration = 3f;
    [Min(1f)] public float maxHealth = 300f;
}
