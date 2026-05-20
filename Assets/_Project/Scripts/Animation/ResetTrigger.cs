using UnityEngine;

public class ResetTrigger : StateMachineBehaviour
{


    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("Attacking");
    }


}

