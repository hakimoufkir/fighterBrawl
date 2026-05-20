using UnityEngine;

public class PowerUpAnimation : StateMachineBehaviour
{
    AudioManager audioManager;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (audioManager == null)
            audioManager = animator.GetComponent<AudioManager>();
        audioManager.PlaySFX("Magic Charge");
    }




}

