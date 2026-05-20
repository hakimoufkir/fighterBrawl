using UnityEngine;

public class MagicAttackAnimation : StateMachineBehaviour
{
    [SerializeField]
    private float fireballNormalizedTime = .35f;

    private bool hasShot;
    private Player player;
    private ActionControl actionControl;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        hasShot = false;
        player = animator.GetComponent<Player>();
        actionControl = animator.GetComponent<ActionControl>();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (hasShot || stateInfo.normalizedTime < fireballNormalizedTime)
            return;

        if (player == null)
            player = animator.GetComponent<Player>();
        if (actionControl == null)
            actionControl = animator.GetComponent<ActionControl>();
        if (player == null || actionControl == null || !player.IsOwner)
            return;

        actionControl.Shoot(player.NetworkObjectId);
        hasShot = true;
    }
}

