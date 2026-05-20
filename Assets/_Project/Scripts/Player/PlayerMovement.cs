using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour
{
    private bool pcInput;

    private Animator animator;

    private float HInput = 0, VInput = 0;
    private float tempH = 0, tempV = 0;
    [SerializeField]
    private float lerpSpeed = 10;
    [SerializeField]
    private float movementThreshold = .01f;
    public float rotationStartSpeed = 250;
    public float slowRotationSpeed = 50;
    [HideInInspector]
    public float selfRotationSpeed;
    [HideInInspector]
    [FormerlySerializedAs("oponentRotationSpeed")]
    public float opponentRotationSpeed;
    public bool canSelfRotate = true;
    [FormerlySerializedAs("canOponentRotate")]
    public bool canOpponentRotate = true;


    [HideInInspector]
    public Vector3 jumpForce;
    public int jumpUpForce = 5;
    public int jumpDashForce = 5;
    public byte airSpeedMultiplier = 6;

    private Rigidbody rb;

    public Joystick joystick;

    [FormerlySerializedAs("oponent")]
    public Transform opponent;

    public bool canMove = true;
    public bool isGrounded = true;
    public bool isJumping = false;

    private Vector3 direction;
    private Quaternion rotation;
    public float stopRotationWaitTime = .2f;

    private void Start()
    {
        selfRotationSpeed = rotationStartSpeed;
        Manager manager = FindAnyObjectByType<Manager>();
        pcInput = manager == null || manager.pcInput;
        if (manager != null && manager.useJoystickPack && manager.joystick != null)
        {
            joystick = manager.joystick.GetComponent<Joystick>();
            joystick.gameObject.SetActive(!pcInput || manager.showJoystickOnDesktop);
        }
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (pcInput)
            GetPcInput();

        if (joystick != null && joystick.gameObject.activeInHierarchy)
            GetJoystickInput(pcInput);

        SmoothInput();
        
        if (opponent != null)
            RotatePlayer();

        animator.SetFloat("VInput", VInput);
        animator.SetFloat("HInput", HInput);
    }

    public void Jump()
    {
        if (!isGrounded || isJumping)
            return;
        isJumping = true;
        jumpForce = new Vector3(HInput * jumpDashForce, jumpUpForce, VInput * jumpDashForce).normalized * airSpeedMultiplier;
        animator.applyRootMotion = false;
        animator.SetBool("IsJumping", true);
        rb.AddRelativeForce(jumpForce, ForceMode.Impulse);
    }

    private void RotatePlayer()
    {
        if (canSelfRotate)
        {
            direction = opponent.position - transform.position;
            direction.y = 0;
            rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, selfRotationSpeed * Time.deltaTime);
        }
        if (canOpponentRotate)
        {
            direction = transform.position - opponent.position;
            direction.y = 0;
            rotation = Quaternion.LookRotation(direction);
            opponent.rotation = Quaternion.RotateTowards(opponent.rotation, rotation, opponentRotationSpeed * Time.deltaTime);
        }
    }

    public void StopSelfRotation()
    {
        StartCoroutine(DisableRotation(true));
    }

    public void StopOpponentRotation()
    {
        StartCoroutine(DisableRotation(false));
    }

    private IEnumerator DisableRotation(bool isSelf)
    {
        yield return new WaitForSeconds(stopRotationWaitTime);
        if (isSelf)
            canSelfRotate = false;
        else
            canOpponentRotate = false;
    }

    public void SlowSelfRotation()
    {
        selfRotationSpeed = slowRotationSpeed;
        canSelfRotate = true;

    }

    public void SlowOpponentRotation()
    {
        opponentRotationSpeed = slowRotationSpeed;
        canOpponentRotate = true;
    }

    public void ResetSelfRotation()
    {
        selfRotationSpeed = rotationStartSpeed;
        canSelfRotate = true;
    }

    public void ResetOpponentRotation()
    {
        opponentRotationSpeed = rotationStartSpeed;
        canOpponentRotate = true;
    }

    private void GetJoystickInput(bool keepKeyboardFallback)
    {
        if (joystick == null)
            return;

        float joystickH = joystick.Horizontal;
        if (joystickH > .33) joystickH = 1;
        else if (joystickH < -.33) joystickH = -1;
        else joystickH = 0;

        float joystickV = joystick.Vertical;
        if (joystickV > .33) joystickV = 1;
        else if (joystickV < -.33) joystickV = -1;
        else joystickV = 0;

        if (keepKeyboardFallback && joystickH == 0 && joystickV == 0)
            return;

        tempH = joystickH;
        tempV = joystickV;
    }

    private void GetPcInput()
    {
        tempH = Input.GetAxisRaw("Horizontal");
        tempV = Input.GetAxisRaw("Vertical");

    }

    public void SmoothInput()
    {
        HInput = Mathf.Lerp(HInput, tempH, lerpSpeed * Time.deltaTime);
        VInput = Mathf.Lerp(VInput, tempV, lerpSpeed * Time.deltaTime);
        if (HInput < movementThreshold && HInput > -movementThreshold && tempH == 0)
            HInput = 0;

        if (VInput < movementThreshold && VInput > -movementThreshold && tempV == 0)
            VInput = 0;
    }

    public void FreezePosition()
    {
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezePositionX;
    }

    public void ResetConstraints()
    {
        rb.constraints = RigidbodyConstraints.None;
    }
}
