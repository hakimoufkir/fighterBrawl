using UnityEngine;

public class ShieldImpactAnimation : StateMachineBehaviour
{
    private Transform blockHolder;
    public GameObject blockParticle;
    private AudioManager audioManager;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(blockHolder == null)
        {
            blockHolder = animator.GetComponent<Player>().blockHolder;
            audioManager = animator.GetComponent<AudioManager>();
        }
        GameObject particle = Instantiate(blockParticle, blockHolder);
        Destroy(particle, 1f);
        audioManager.PlaySFX("Shield Impact");
    }




}

