using Mirror;
using UnityEngine;

public class SpinningObject : NetworkBehaviour
{
    public float rotateSpeed = 90f;

    [ServerCallback]
    private void Update()
    {
        // Berputar di server, pergerakan direplikasi via NetworkTransform
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
    }
}
