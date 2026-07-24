using Mirror;
using UnityEngine;

public class DamageHazardTrigger : MonoBehaviour
{
    public int damageAmount = 10;
    public float damageCooldown = 1.0f; // Jeda waktu antar damage (detik)

    private float nextDamageTime = 0f;

    // Terpicu saat pertama kali menyentuh trigger
    private void OnTriggerEnter(Collider other)
    {
        TryApplyDamage(other);
    }

    // Terpicu secara berkala selama player berdiri di dalam area hazard
    private void OnTriggerStay(Collider other)
    {
        if (Time.time >= nextDamageTime)
        {
            if (TryApplyDamage(other))
            {
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }

    // Terpicu jika Collider hazard tidak dicentang 'Is Trigger' (Fisik Solid/Padat)
    private void OnCollisionEnter(Collision collision)
    {
        TryApplyDamage(collision.gameObject.GetComponent<Collider>());
    }

    private bool TryApplyDamage(Collider other)
    {
        if (other == null) return false;

        // Gunakan GetComponentInParent agar tetap ketemu jika Collider player berada di child object
        NetworkIdentity identity = other.GetComponentInParent<NetworkIdentity>();
        if (identity == null || !identity.isLocalPlayer) return false;

        PlayerStats stats = other.GetComponentInParent<PlayerStats>();
        if (stats != null)
        {
            stats.CmdTakeDamage(damageAmount);
            Debug.Log($"Hazard dealing {damageAmount} damage to {other.gameObject.name}");
            return true;
        }

        return false;
    }
}