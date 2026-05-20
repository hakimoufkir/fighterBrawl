using UnityEngine;

public class ResetHitTrigger : StateMachineBehaviour
{


    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("GotHit");
    }


}

