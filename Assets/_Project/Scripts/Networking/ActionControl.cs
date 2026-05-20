using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ActionControl : NetworkBehaviour
{
    public void Damage(ulong id, int damage, string type)
    {
        if (IsServer)
            DamageClientsRpc(id, damage, type);
        else
            DamageServerRpc(id, damage, type);
    }

    public void Block(ulong id, string type)
    {
        if (IsServer)
            BlockClientsRpc(id, type);
        else
            BlockServerRpc(id, type);
    }

    public void Shoot(ulong id)
    {
        if (IsServer)
            ShootClientsRpc(id);
        else
            ShootServerRpc(id);
    }

    public void ResetAllPlayers()
    {
        List<ulong> allPlayerId = Manager.GetAllPlayer();

        if (IsServer)
        {
            foreach (ulong id in allPlayerId)
                ResetPlayerClientsRpc(id);
        }
        else
        {
            foreach (ulong id in allPlayerId)
                ResetPlayerServerRpc(id);
        }
    }

    public void SetOwnRatio(ulong id, string ratio)
    {
        if (IsServer)
            SetOwnRatioClientsRpc(id, ratio);
        else
            SetOwnRatioServerRpc(id, ratio);
    }

    [Rpc(SendTo.Server)]
    public void DamageServerRpc(ulong id, int damage, string type)
    {
        DamageClientsRpc(id, damage, type);
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void DamageClientsRpc(ulong id, int damage, string type)
    {
        if (Manager.TryGetPlayer(id, out Player player))
            player.TakeDamage(damage, type);
    }

    [Rpc(SendTo.Server)]
    public void BlockServerRpc(ulong id, string type)
    {
        BlockClientsRpc(id, type);
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void BlockClientsRpc(ulong id, string type)
    {
        if (Manager.TryGetPlayer(id, out Player player))
            player.BlockAttack(type);
    }

    [Rpc(SendTo.Server)]
    public void SetOwnRatioServerRpc(ulong id, string ratio)
    {
        SetOwnRatioClientsRpc(id, ratio);
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void SetOwnRatioClientsRpc(ulong id, string ratio)
    {
        if (Manager.TryGetPlayer(id, out Player player))
            player.SetMyRatio(ratio);
    }

    [Rpc(SendTo.Server)]
    public void ShootServerRpc(ulong id)
    {
        ShootClientsRpc(id);
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void ShootClientsRpc(ulong id)
    {
        if (Manager.TryGetPlayer(id, out Player player))
            player.ShootFireball();
    }

    [Rpc(SendTo.Server)]
    public void ResetPlayerServerRpc(ulong id)
    {
        ResetPlayerClientsRpc(id);
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void ResetPlayerClientsRpc(ulong id)
    {
        if (Manager.TryGetPlayer(id, out Player player))
            player.ResetAll();
    }
}
