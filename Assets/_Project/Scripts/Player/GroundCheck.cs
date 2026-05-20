using UnityEngine;
using UnityEngine.Serialization;

public class GroundCheck : MonoBehaviour
{
    PlayerMovement playerMovement;
    Animator animator;
    [FormerlySerializedAs("otherGroundCHeck")]
    public GroundCheck otherGroundCheck;
    public bool isGrounded = true;

    private void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
        animator = GetComponentInParent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.applyRootMotion = true;
            animator.SetBool("IsGrounded", true);
            playerMovement.isJumping = false;
            animator.SetBool("IsJumping", false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            isGrounded = false;
            if (otherGroundCheck != null && otherGroundCheck.isGrounded)
                return;
            playerMovement.isGrounded = false;
            animator.SetBool("IsGrounded", false);
        }
    }
}
