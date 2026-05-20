using UnityEngine;

public class JumpControl : StateMachineBehaviour
{
    public AudioManager audioManager;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (audioManager == null)
        {
            audioManager = animator.GetComponent<AudioManager>();
        }
        audioManager.PlaySFX("Land");
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerMovement playerMovement = animator.GetComponent<PlayerMovement>();
        if (playerMovement != null)
            playerMovement.isGrounded = true;
    }
}

