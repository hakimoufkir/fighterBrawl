using UnityEngine;

public class StopMoving : StateMachineBehaviour
{

    private GameObject player;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = animator.gameObject;
        

        if (player.name == "local player")
        {
            player.GetComponent<PlayerMovement>().StopSelfRotation();
            Attack.CanDamage();
        }
        else
            GameObject.Find("local player").GetComponent<PlayerMovement>().StopOpponentRotation();
    }


}

