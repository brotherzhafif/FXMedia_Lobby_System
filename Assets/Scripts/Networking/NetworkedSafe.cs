using Mirror;
using UnityEngine;

public class NetworkedSafe : NetworkBehaviour
{
    [SyncVar]
    public bool isOpen = false;

    [ClientRpc]
    public void RpcPlaySafeOpenEffects()
    {
        Debug.Log("Safe opened! Playing unlock sound and animation for everyone nearby.");
        // Placeholder: nanti bisa diganti manipulasi mesh/animator/audio beneran
        GetComponent<Renderer>().material.color = Color.green; // visual sederhana biar keliatan efeknya
    }
}