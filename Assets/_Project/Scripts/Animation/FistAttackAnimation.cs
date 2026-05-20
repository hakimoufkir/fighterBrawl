using UnityEngine;

public class FistAttackAnimation : StateMachineBehaviour
{
    public AudioManager audioManager;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (audioManager == null)
        {
            audioManager = animator.GetComponent<AudioManager>();
        }
        audioManager.PlaySFX("Fist Swing");
    }




}

