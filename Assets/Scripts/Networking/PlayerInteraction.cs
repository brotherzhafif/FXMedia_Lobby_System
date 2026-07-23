using Mirror;
using UnityEngine;
using TMPro;

public class PlayerInteraction : NetworkBehaviour
{
    public TMP_Text interactionFeedbackText; // drag manual atau cari otomatis

    [SyncVar]
    public bool debugHasKey = false;


    void Start()
    {
        if (isLocalPlayer && interactionFeedbackText == null)
        {
            GameObject found = GameObject.Find("StatusText");
            if (found != null) interactionFeedbackText = found.GetComponent<TMP_Text>();
        }
    }

    void OnGUI()
    {
        if (!isLocalPlayer) return;

        // UI sederhana menggunakan OnGUI untuk keperluan demo / testing
        GUILayout.BeginArea(new Rect(10, 100, 200, 100));
        if (GUILayout.Button(debugHasKey ? "[Demo] Drop Gold Key" : "[Demo] Pickup Gold Key", GUILayout.Height(40)))
        {
            CmdToggleKey();
        }
        GUILayout.EndArea();
    }

    [Command]
    private void CmdToggleKey()
    {
        debugHasKey = !debugHasKey;
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            CmdRequestInteraction();
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            PlayerStats stats = GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.CmdTakeDamage(10);
            }
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            GameObject safe = GameObject.Find("QuestSafe");
            if (safe != null)
            {
                CmdInteractWithSafe(safe);
            }
            else
            {
                Debug.LogWarning("No QuestSafe found in scene to interact with.");
            }
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            CmdChangeColor();
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            PlayerInventory inv = GetComponent<PlayerInventory>();
            if (inv != null)
            {
                inv.CmdAddItem("Gold Key");
            }
        }
    }

    [Command]
    private void CmdChangeColor()
    {
        PlayerVisuals visuals = GetComponent<PlayerVisuals>();
        if (visuals != null)
        {
            visuals.SetRandomColor();
        }
    }

    [Command]
    private void CmdRequestInteraction()
    {
        Debug.Log($"Server handling interaction request from connection ID: {connectionToClient.connectionId}");

        bool actionAllowed = false;

        if (!actionAllowed)
        {
            TargetNotifyActionFailed(connectionToClient, "Action Rejected: Cooldown active.");
            return;
        }

        RpcTriggerInteractionEffects();
    }

    [ClientRpc]
    private void RpcTriggerInteractionEffects()
    {
        Debug.Log("Client received broadcast RPC: Triggering global visual effects.");
    }

    [TargetRpc]
    private void TargetNotifyActionFailed(NetworkConnection targetConnection, string reason)
    {
        Debug.Log($"Private Client Notification received: {reason}");
        if (interactionFeedbackText != null)
        {
            interactionFeedbackText.text = $"[E pressed] {reason}";
        }
    }

    [Command]
    private void CmdInteractWithSafe(GameObject safeObj)
    {
        bool hasKey = debugHasKey; // test validation menggunakan demo button

        NetworkedSafe safe = safeObj.GetComponent<NetworkedSafe>();
        if (safe == null) return;

        if (hasKey)
        {
            safe.isOpen = true;
            safe.RpcPlaySafeOpenEffects();
            TargetDisplayFeedback(connectionToClient, "Success! Brankas berhasil dibuka.");
        }
        else
        {
            TargetDisplayFeedback(connectionToClient, "Gagal: You require the Gold Skeleton Key.");
        }
    }

    [TargetRpc]
    private void TargetDisplayFeedback(NetworkConnection targetConnection, string message)
    {
        Debug.Log($"Feedback received: {message}");
        if (interactionFeedbackText != null)
        {
            interactionFeedbackText.text = $"[Safe] {message}";
        }
    }
}