using Mirror;
using UnityEngine;

public class PendulumSwing : NetworkBehaviour
{
    public float swingSpeed = 2.0f;
    public float maxAngle = 45.0f;

    private void Update()
    {
        // Hanya kalkulasi rotasi di Server (Host atau Dedicated Server).
        // Hasil rotasi akan direplikasi ke semua Client secara otomatis oleh komponen NetworkTransformUnreliable.
        if (isServer)
        {
            float angle = Mathf.Sin(Time.time * swingSpeed) * maxAngle;
            transform.localRotation = Quaternion.Euler(0, 0, angle);
        }
    }
}
