using Unity.Netcode.Components;
using UnityEngine;

public class SwordAttack : Attack
{
    public ActionControl actionControl;
    public int damage = 7;
    public Animator animator;
    public NetworkAnimator networkAnimator;

    private void Awake()
    {
        if (actionControl == null)
            actionControl = GetComponentInParent<ActionControl>();
        if (animator == null)
            animator = GetComponentInParent<Animator>();
        if (networkAnimator == null)
            networkAnimator = GetComponentInParent<NetworkAnimator>();
    }

    public override void DealDamage(ulong id, bool isBlocked)
    {
        if (!isBlocked)
        {
            actionControl.Damage(id, damage, "Sword");
        }
        else
        {
            animator.SetTrigger("Deflected");
            if (networkAnimator != null)
                networkAnimator.SetTrigger("Deflected");
            actionControl.Block(id, "Sword");
        }
    }
}
