using UnityEngine;

public class StartMoving : StateMachineBehaviour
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

        playerScript.DisableShield();

        if (player.name == "local player")
        {
            if (playerMovement == null)
                playerMovement = player.GetComponent<PlayerMovement>();
            playerMovement.canSelfRotate = true;
            playerMovement.ResetSelfRotation();

            Attack.CantDamage();
        }
        else
        {
            if (playerMovement == null)
                playerMovement = GameObject.Find("local player").GetComponent<PlayerMovement>();
            playerMovement.canOpponentRotate = true;
            playerMovement.ResetOpponentRotation();
        }
    }
}

