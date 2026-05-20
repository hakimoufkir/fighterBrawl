using Unity.Netcode;
using UnityEngine;

public class FireBall : MonoBehaviour
{
    [SerializeField]
    private GameObject explosion;
    [SerializeField]
    private float destroyDelay = .2f;
    public float explosionShakeMag = .1f, explosionRotMag = 2f;
    private ActionControl actionControl;
    public int damage = 30;
    private Shake camShake;
    private Rigidbody rb;
    private string ownerName;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (Camera.main != null)
            camShake = Camera.main.GetComponent<Shake>();
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.name == ownerName)
            return;

        if (rb != null)
            rb.linearVelocity = Vector3.zero;
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject, destroyDelay);

        if (!other.CompareTag("Player"))
        {
            if (camShake != null)
                camShake.ShakeCam(explosionShakeMag, explosionRotMag);
            return;
        }

        NetworkObject networkObject = other.GetComponent<NetworkObject>();
        if (networkObject == null)
            networkObject = other.transform.root.GetComponent<NetworkObject>();

        if (ownerName == "local player" && networkObject != null)
            actionControl.Damage(networkObject.NetworkObjectId, damage, "Magic");
    }
    
    public void Initialize(ActionControl control, string owner)
    {
        actionControl = control;
        ownerName = owner;
    }
}
