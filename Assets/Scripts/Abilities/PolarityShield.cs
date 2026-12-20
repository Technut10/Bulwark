using UnityEngine;

public class PolarityShield : Ability<PolarityShieldData>
{
    [SerializeField] private ShieldBarrier barrier;

   

    // Cooldown starts when the shield drops, not when it's raised.
    protected override bool StartsCooldownOnActivate => false;

    protected override void OnEnable()
    {
        base.OnEnable();
        // TODO 1: Subscribe OnBarrierLowered to the barrier's Lowered event.
        barrier.Lowered += OnBarrierLowered;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        // TODO 2: Unsubscribe it.
        barrier.Lowered -= OnBarrierLowered; 
    }

    // TODO 3: Only allow activating if the barrier isn't already up.
    protected override bool CanActivate() => !barrier.IsUp;
          

    protected override void Activate()
    {
        
        // TODO 4: Raise the barrier, passing in this ability's data and Bulwark as the owner.
        barrier.Raise(data, gameObject);
    }

    private void OnBarrierLowered()
    {
        // TODO 5: Start the cooldown.
        StartCooldown();
       
    }
}
