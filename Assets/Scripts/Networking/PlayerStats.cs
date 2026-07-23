using Mirror;
using UnityEngine;

public class PlayerStats : NetworkBehaviour
{
    [SyncVar]
    public int health = 100;

    [Command]
    public void CmdTakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        Debug.Log($"Server calculated new health: {health}");
    }
}