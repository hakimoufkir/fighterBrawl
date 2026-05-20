using System.Collections;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class Player : NetworkBehaviour
{
    private AudioManager audioManager;
    [SerializeField]
    private Shake camShake;
    public Manager manager;
    public Collider shieldCollider;
    public int maxHealth = 100;
    public RectTransform myHealth;
    public RectTransform myHealthHolder;
    private Animator animator;
    private Animator shootAnimator;
    private NetworkAnimator networkAnimator;
    public Transform hitHolder, blockHolder;
    public GameObject fistHitParticle, swordHitParticle;
    public float shakeDelay = .1f;
    public int currentHealth;
    private Vector3 initialPos;
    private Vector3 initialRot;
    [SerializeField]
    private MeshRenderer shield;

    private TextMeshProUGUI myRatio;

    private int winCount, loseCount;

    [SerializeField]
    private Transform fireballPos;
    [SerializeField]
    private GameObject fireBall;
    private float fireBallShakePosMag, fireBallShakeRotMag;
    [SerializeField]
    private int shootForce = 5;
    [SerializeField]
    public float shootingDelay = .1f;

    public Vector3 scale;
    public string ratio;
    public bool isDead, isWinner;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        networkAnimator = GetComponent<NetworkAnimator>();

        if (networkAnimator != null && networkAnimator.Animator == null)
            networkAnimator.Animator = animator;
    }

    private void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        if (networkAnimator == null)
            networkAnimator = GetComponent<NetworkAnimator>();
        audioManager = GetComponent<AudioManager>();
        manager = FindAnyObjectByType<Manager>();
        shootAnimator = manager.shootAnimator;

        fireBallShakePosMag = fireBall.GetComponent<FireBall>().explosionShakeMag;
        fireBallShakeRotMag = fireBall.GetComponent<FireBall>().explosionRotMag;

        SetupHealthBar();
        ResetAll();
    }
    
    public void SaveInitialPosition()
    {
        initialPos = transform.position;
        initialRot = transform.eulerAngles;
    }

    private void SetupHealthBar()
    {
        if (IsOwner)
        {
            myHealth = GameObject.Find("local player health").GetComponent<RectTransform>();
            myHealthHolder = GameObject.Find("local player health holder").GetComponent<RectTransform>();
            myRatio = GameObject.Find("local player ratio").GetComponent<TextMeshProUGUI>();
        }
        else
        {
            myHealth = GameObject.Find("opponent health").GetComponent<RectTransform>();
            myHealthHolder = GameObject.Find("opponent health holder").GetComponent<RectTransform>();
            myRatio = GameObject.Find("opponent ratio").GetComponent<TextMeshProUGUI>();
        }
    }

    public void TakeDamage(int damage, string type)
    {
        if (isDead)
            return;

        if (type == "Magic")
            camShake.ShakeCam(fireBallShakePosMag, fireBallShakeRotMag);
        else
            camShake.ShakeCam(shakeDelay);

        if (type == "Sword")
        {
            audioManager.PlaySFX("Sword Hit");
            GameObject particle = Instantiate(swordHitParticle, hitHolder);
            Destroy(particle, 1f);
        }
        else if (type == "Fist")
        {
            audioManager.PlaySFX("Fist Hit");
            GameObject particle = Instantiate(fistHitParticle, hitHolder);
            Destroy(particle, 1f);
        }

        audioManager.PlaySFX("Pain");

        currentHealth -= damage;
        if (currentHealth < 0)
            currentHealth = 0;
        SetHealthBar(currentHealth);

        if (IsOwner)
        {
            if (currentHealth == 0)
                Die();
            animator.SetInteger("HitNO", Random.Range(1, 4));
            networkAnimator.SetTrigger("GotHit");
        }

        if (currentHealth == 0 && !IsOwner)
            manager.localPlayer.GetComponent<Player>().Win();
    }

    public void BlockAttack(string type)
    {
        animator.SetTrigger("Blocked");
    }

    private void SetHealthBar(int amount)
    {
        scale.x = (float)amount / maxHealth;
        myHealth.localScale = scale;
    }

    public void DisableShield()
    {
        shieldCollider.enabled = false;
    }

    public void EnableShield()
    {
        shieldCollider.enabled = true;
    }

    public void ResetAll()
    {
        manager.disableControl = false;
        isDead = false;
        isWinner = false;
        Attack.isWinner = false;
        animator.SetBool("Dead", false);
        animator.SetBool("Win", false);
        animator.SetBool("Armed", false);
        scale = Vector3.one;
        myHealthHolder.localScale = scale;
        currentHealth = maxHealth;
        SetHealthBar(maxHealth);
        transform.position = initialPos;
        transform.eulerAngles = initialRot;
        shield.enabled = true;
        GetComponent<PlayerMovement>().isGrounded = true;

        if (IsOwner)
        {
            if (shootAnimator != null && shootAnimator.isActiveAndEnabled)
                shootAnimator.Play("Shoot Recovering");
            RefreshRatio();
        }
    }

    public void RefreshRatio()
    {
        winCount = PlayerPrefs.GetInt("Win Count");
        loseCount = PlayerPrefs.GetInt("Lose Count");

        if (winCount == 0 && loseCount == 0)
            ratio = "First Match!";
        else if (loseCount == 0)
            ratio = "Undefeated!";
        else
            ratio = ((float)winCount / loseCount).ToString();

        GetComponent<ActionControl>().SetOwnRatio(NetworkObjectId, ratio);
    }

    public void SetMyRatio(string newRatio)
    {
        SetupHealthBar();
        myRatio.SetText(newRatio);
    }

    public void Die()
    {
        isDead = true;
        PlayerPrefs.SetInt("Lose Count", PlayerPrefs.GetInt("Lose Count") + 1);
        RefreshRatio();
        animator.SetBool("Dead", true);
        manager.reMatchButton.gameObject.SetActive(true);
        manager.disableControl = true;
        audioManager.PlaySFX("Defeat");
        Debug.Log("Local player died.");
    }

    public void Win()
    {
        isWinner = true;
        PlayerPrefs.SetInt("Win Count", PlayerPrefs.GetInt("Win Count") + 1);
        RefreshRatio();
        animator.SetBool("Win", true);
        audioManager.PlaySFX("Victory");
        manager.disableControl = true;
        Debug.Log("Local player won.");
    }

    private void OnDisable()
    {
        scale = Vector3.zero;
        if (myHealthHolder != null)
            myHealthHolder.localScale = scale;
    }

    public void HideShield()
    {
        shield.enabled = false;
    }

    public void ShootFireball()
    {
        if (!IsOwner)
            return;

        StartCoroutine(ShootFireballAfterDelay());
    }

    private IEnumerator ShootFireballAfterDelay()
    {
        yield return new WaitForSeconds(shootingDelay);
        Shooting();
    }

    private void Shooting()
    {
        var tempFireBall = Instantiate(fireBall, fireballPos.position, fireballPos.rotation);
        tempFireBall.GetComponent<FireBall>().Initialize(GetComponent<ActionControl>(), gameObject.name);
        tempFireBall.GetComponent<Rigidbody>().AddForce(fireballPos.forward * shootForce, ForceMode.Impulse);
        audioManager.PlaySFX("Magic Shoot");
    }
}
