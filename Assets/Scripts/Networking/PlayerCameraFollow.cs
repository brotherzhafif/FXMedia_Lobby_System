using Mirror;
using UnityEngine;

public class PlayerCameraFollow : NetworkBehaviour
{
    public Vector3 offset = new Vector3(0f, 3.5f, -6f);
    public Vector3 rotationAngle = new Vector3(20f, 0f, 0f);
    public float followSpeed = 10f;

    private Camera targetCam;
    public bool isFollowing = false;

    public void AttachCamera()
    {
        if (!isLocalPlayer) return;

        targetCam = Camera.main;
        if (targetCam == null)
        {
            targetCam = FindAnyObjectByType<Camera>();
        }

        if (targetCam != null)
        {
            targetCam.transform.SetParent(null); // Lepas dari parent agar pergerakan murni diatur LateUpdate
            targetCam.transform.rotation = Quaternion.Euler(rotationAngle);
            isFollowing = true;
            Debug.Log($"Camera actively following Local Player ({gameObject.name})!");
        }
        else
        {
            Debug.LogWarning("No Camera found in scene to attach!");
        }
    }

    public void DetachCamera()
    {
        if (!isLocalPlayer) return;

        isFollowing = false;

        if (targetCam == null)
        {
            targetCam = Camera.main;
            if (targetCam == null) targetCam = FindAnyObjectByType<Camera>();
        }

        if (targetCam != null)
        {
            targetCam.transform.SetParent(null);
            targetCam.transform.position = new Vector3(0, 5, -10);
            targetCam.transform.rotation = Quaternion.Euler(15, 0, 0);
            Debug.Log("Camera detached and reset to initial Lobby position.");
        }
    }

    private void LateUpdate()
    {
        // Kamera mengikuti player secara terus-menerus setiap frame HANYA saat isFollowing == true
        if (!isLocalPlayer || !isFollowing || targetCam == null) return;

        Vector3 desiredPosition = transform.position + offset;
        targetCam.transform.position = Vector3.Lerp(targetCam.transform.position, desiredPosition, Time.deltaTime * followSpeed);
        targetCam.transform.rotation = Quaternion.Euler(rotationAngle);
    }

    private void OnDestroy()
    {
        DetachCamera();
    }
}
