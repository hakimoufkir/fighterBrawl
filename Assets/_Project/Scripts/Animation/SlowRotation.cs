using UnityEngine;

public class SlowRotation : StateMachineBehaviour
{
    private GameObject player;
    private PlayerMovement playerMovement;
    private Player playerScript;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player == null)
        {
            player = animator.gameObject;
            playerScript = player.GetComponent<Player>();
        }
        
        playerScript.EnableShield();

        if (player.name == "local player")
        {
            if (playerMovement == null)
                playerMovement = player.GetComponent<PlayerMovement>();
            playerMovement.SlowSelfRotation();

        }
        else
        {
            if (playerMovement == null)
                playerMovement = GameObject.Find("local player").GetComponent<PlayerMovement>();
            playerMovement.SlowOpponentRotation();
        }
    }


    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player.name == "local player")
        {
            if (playerMovement == null)
                playerMovement = player.GetComponent<PlayerMovement>();
            playerMovement.ResetSelfRotation();

        }
        else
        {
            if (playerMovement == null)
                playerMovement = GameObject.Find("local player").GetComponent<PlayerMovement>();
            playerMovement.ResetOpponentRotation();
        }
    }
}

