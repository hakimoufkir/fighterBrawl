using Unity.Netcode;
using UnityEngine;

public class Attack : NetworkBehaviour
{
    private static bool canDamage = false;
    public static bool isWinner;

    private void OnTriggerEnter(Collider other)
    {
        if (!canDamage || isWinner)
            return;

        if (other.name == "local player")
            return;
        bool hitPlayer = other.CompareTag("Player");
        bool hitShield = other.CompareTag("Shield");
        if (!hitPlayer && !hitShield)
            return;

        NetworkObject networkObject = other.transform.root.GetComponent<NetworkObject>();
        if (networkObject == null)
            return;

        DealDamage(networkObject.NetworkObjectId, hitShield);
        canDamage = false;
    }

    public virtual void DealDamage(ulong id, bool isBlocked)
    {
        Debug.Log("You have hit the opponent. Dealing damage");
    }

    public static void CanDamage()
    {
        canDamage = true;
    }

    public static void CantDamage()
    {
        canDamage = false;
    }
}
