using Mirror;
using UnityEngine;

public class DamageHazardTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger entered by: {other.gameObject.name}");

        NetworkIdentity identity = other.GetComponent<NetworkIdentity>();
        if (identity == null || !identity.isLocalPlayer) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.CmdTakeDamage(10);
        }
    }
}