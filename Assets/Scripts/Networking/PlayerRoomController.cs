using Mirror;
using UnityEngine;

public class PlayerRoomController : NetworkBehaviour
{
    // Gunakan SyncVar agar perubahan status aktif disinkronkan ke SEMUA client
    [SyncVar(hook = nameof(OnPlayerActiveChanged))]
    public bool isPlayerActive = false;

    public override void OnStartLocalPlayer()
    {
        // Sembunyikan player lokal di server & client saat pertama kali spawn di Lobby
        CmdSetPlayerActive(false);
    }

    public void OnEnterRoom()
    {
        if (!isLocalPlayer) return;

        // Reset posisi ke titik awal spawn
        transform.position = new Vector3(0, 1, 0);

        // Reset Darah / HP ke 100 di server
        CmdResetStats();

        // Tampilkan visual player di SEMUA client
        CmdSetPlayerActive(true);
    }

    public void OnExitRoom()
    {
        if (!isLocalPlayer) return;

        // Reset HP ke 100 di server
        CmdResetStats();

        // Sembunyikan visual player di SEMUA client
        CmdSetPlayerActive(false);
    }

    [Command]
    private void CmdSetPlayerActive(bool active)
    {
        isPlayerActive = active;
    }

    [Command]
    private void CmdResetStats()
    {
        PlayerStats stats = GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.health = 100;
        }
    }

    private void OnPlayerActiveChanged(bool oldState, bool newState)
    {
        ApplyActiveState(newState);
    }

    private void ApplyActiveState(bool active)
    {
        // 1. Sembunyikan / Tampilkan Mesh Visual 3D pada semua client
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            r.enabled = active;
        }

        // 2. Sembunyikan / Tampilkan World UI (Health Bar di atas kepala) pada semua client
        Canvas[] canvases = GetComponentsInChildren<Canvas>(true);
        foreach (Canvas c in canvases)
        {
            c.enabled = active;
        }

        // 3. Matikan / Aktifkan Kontrol Pergerakan jika ini local player
        if (isLocalPlayer)
        {
            PlayerMovement movement = GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.enabled = active;
            }
        }
    }
}
