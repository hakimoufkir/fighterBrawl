using Unity.Netcode;
using UnityEngine;

public class PlayerSetup : NetworkBehaviour
{
    public Behaviour[] componentsToDisable;
    public Collider[] collidersToDisable;

    public string player_id;
    public ulong net_id;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        
        Transform spawn1 = GameObject.Find("Spawn Point 1").transform;
        Transform spawn2 = GameObject.Find("Spawn Point 2").transform;

        if (OwnerClientId == 0)
        {
            transform.position = spawn1.position;
            transform.rotation = spawn1.rotation;
        }
        else
        {
            transform.position = spawn2.position;
            transform.rotation = spawn2.rotation;
        }

        GetComponent<Player>().SaveInitialPosition();
        
        player_id = NetworkObjectId.ToString();
        net_id = NetworkObjectId;
        Player player = GetComponent<Player>();
        Manager.RegisterPlayer(net_id, player);

        if (!IsOwner)
        {
            gameObject.name = "opponent";
            GameObject localPlayer = GameObject.Find("local player");
            if (localPlayer != null)
            {
                localPlayer.GetComponent<PlayerMovement>().opponent = transform;
                Debug.Log("Opponent set for local player.");
            }

            for (int i = 0; i < componentsToDisable.Length; i++)
                componentsToDisable[i].enabled = false;

            for (int i = 0; i < collidersToDisable.Length; i++)
                collidersToDisable[i].enabled = false;
        }
        else
        {
            gameObject.name = "local player";
            if (IsServer)
                Manager.isServer = true;

            GameObject opponent = GameObject.Find("opponent");
            PlayerMovement playerMovement = GetComponent<PlayerMovement>();
            if (playerMovement.opponent == null && opponent != null)
            {
                playerMovement.opponent = opponent.transform;
                Debug.Log("Opponent set for local player.");
            }
        }
    }

    public override void OnNetworkDespawn()
    {
        Manager.UnRegisterPlayer(net_id);
        base.OnNetworkDespawn();
    }

    private void OnDisable()
    {
        Manager.UnRegisterPlayer(net_id);
    }
}
