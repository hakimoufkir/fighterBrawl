using UnityEngine;

public class DeathAnimation : StateMachineBehaviour
{
    public AudioManager audioManager;
    private PlayerMovement playerMovement;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (audioManager == null)
        {
            audioManager = animator.GetComponent<AudioManager>();
            playerMovement = animator.GetComponent<PlayerMovement>();
        }
        audioManager.PlaySFX("Death");
    }


    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerMovement.isGrounded = true;
    }


}

