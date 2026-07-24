using Mirror;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LobbyUIHandler : MonoBehaviour
{
    public TMP_InputField roomNameInput;
    public TMP_Text roomFullErrorText;
    public TMP_Text statusText;

    [Header("UI Containers & Buttons")]
    public GameObject lobbyPanel;      // Drag GameObject induk/container yang berisi semua tombol Lobby & InputField
    public GameObject leaveRoomButton; // Drag Tombol Exit Room

    public string selectedZone = "Zone_Level_Alpha";
    private string currentRoomId = "-";
    private int currentPlayerCount = 0;
    private int currentMaxPlayers = 0;
    private bool isConnected = false;
    private bool inRoom = false;
    private string activeSubScene = "";

    void Start()
    {
        NetworkClient.RegisterHandler<RoomJoinFailedMessage>(OnRoomJoinFailed);
        NetworkClient.RegisterHandler<RoomJoinSuccessMessage>(OnRoomJoinSuccess);
        NetworkClient.RegisterHandler<LoadAdditiveSceneMessage>(OnLoadAdditiveScene);
        NetworkClient.RegisterHandler<RoomInfoMessage>(OnRoomInfoUpdate);

        if (roomFullErrorText != null) roomFullErrorText.gameObject.SetActive(false);

        // Mulai dalam mode Lobby (Lobby Panel ON, Exit Button OFF)
        SetUIMode(false);
        UpdateStatus();
    }

    void Update()
    {
        bool nowConnected = NetworkClient.isConnected;
        if (nowConnected != isConnected)
        {
            isConnected = nowConnected;
            UpdateStatus();
        }
    }

    // Mengatur Mode Tampilan UI (Lobby vs In-Room)
    public void SetUIMode(bool isInRoom)
    {
        inRoom = isInRoom;

        // 1. Sembunyikan Panel Lobby jika sudah masuk room
        if (lobbyPanel != null)
        {
            lobbyPanel.SetActive(!isInRoom);
        }

        // 2. Tampilkan Tombol Exit HANYA jika sudah berada di dalam room
        if (leaveRoomButton != null)
        {
            leaveRoomButton.SetActive(isInRoom);
        }
    }

    void UpdateStatus()
    {
        if (statusText != null)
        {
            statusText.text =
                $"Connected: {isConnected}\n" +
                $"Selected Zone: {selectedZone}\n" +
                $"Current Room: {currentRoomId}\n" +
                $"Players: {currentPlayerCount}/{currentMaxPlayers}";
        }
    }

    public void SelectZoneAlpha()
    {
        selectedZone = "Zone_Level_Alpha";
        UpdateStatus();
    }

    public void SelectZoneBeta()
    {
        selectedZone = "Zone_Level_Beta";
        UpdateStatus();
    }

    public void OnCreateRoomClicked()
    {
        if (inRoom) return;

        string roomName = (roomNameInput != null && !string.IsNullOrEmpty(roomNameInput.text)) ? roomNameInput.text : "Room1";

        NetworkClient.Send(new CreateRoomMessage
        {
            requestedRoomId = roomName,
            playerLimit = 4,
            sceneName = selectedZone
        });
        Debug.Log($"Sent CreateRoomMessage: {roomName}, zone: {selectedZone}");
    }

    public void OnJoinRoomClicked()
    {
        if (inRoom) return;

        string roomName = (roomNameInput != null && !string.IsNullOrEmpty(roomNameInput.text)) ? roomNameInput.text : "Room1";

        NetworkClient.Send(new JoinRoomMessage { targetRoomId = roomName });
        Debug.Log($"Sent JoinRoomMessage: {roomName}");
    }

    public void OnLeaveRoomClicked()
    {
        Debug.Log("Leaving room and resetting state...");

        // 1. Kirim pesan ke server bahwa client ini keluar room
        if (NetworkClient.isConnected && !string.IsNullOrEmpty(currentRoomId) && currentRoomId != "-")
        {
            NetworkClient.Send(new LeaveRoomMessage { roomId = currentRoomId });
        }

        // 2. Sembunyikan avatar player & reset HP ke 100 di semua client
        if (NetworkClient.localPlayer != null)
        {
            PlayerRoomController roomCtrl = NetworkClient.localPlayer.GetComponent<PlayerRoomController>();
            if (roomCtrl != null) roomCtrl.OnExitRoom();

            PlayerCameraFollow camFollow = NetworkClient.localPlayer.GetComponent<PlayerCameraFollow>();
            if (camFollow != null) camFollow.DetachCamera();
        }

        // 3. Unload Additive Sub-Scene di client
        if (!string.IsNullOrEmpty(activeSubScene))
        {
            SceneManager.UnloadSceneAsync(activeSubScene);
            activeSubScene = "";
        }

        // 4. Reset variabel status room dan kembalikan UI ke Mode Lobby
        currentRoomId = "-";
        currentPlayerCount = 0;
        currentMaxPlayers = 0;

        SetUIMode(false);

        if (roomFullErrorText != null) roomFullErrorText.gameObject.SetActive(false);

        UpdateStatus();
    }

    void OnRoomJoinFailed(RoomJoinFailedMessage msg)
    {
        if (roomFullErrorText != null) roomFullErrorText.gameObject.SetActive(true);
        Debug.Log($"Join failed: {msg.reason}");
    }

    void OnRoomJoinSuccess(RoomJoinSuccessMessage msg)
    {
        if (roomFullErrorText != null) roomFullErrorText.gameObject.SetActive(false);

        currentRoomId = msg.roomId;

        // Masuk ke Mode In-Room (Sembunyikan Lobby UI, Tampilkan Exit Button)
        SetUIMode(true);

        UpdateStatus();
        Debug.Log($"Successfully joined room: {msg.roomId}");
    }

    void OnLoadAdditiveScene(LoadAdditiveSceneMessage msg)
    {
        Debug.Log($"Client: loading additive scene '{msg.sceneName}'.");
        activeSubScene = msg.sceneName;

        AsyncOperation op = SceneManager.LoadSceneAsync(msg.sceneName, LoadSceneMode.Additive);
        op.completed += (asyncOp) =>
        {
            // PENTING: Assign NetworkMatch di client lokal agar cocok dengan matchId room
            if (!string.IsNullOrEmpty(currentRoomId) && currentRoomId != "-")
            {
                AssignLocalSceneObjectsToMatch(msg.sceneName, currentRoomId);
            }

            // Setelah scene ter-load, tampilkan avatar player & hubungkan kamera
            if (NetworkClient.localPlayer != null)
            {
                PlayerRoomController roomCtrl = NetworkClient.localPlayer.GetComponent<PlayerRoomController>();
                if (roomCtrl != null)
                {
                    roomCtrl.OnEnterRoom();
                }

                PlayerCameraFollow camFollow = NetworkClient.localPlayer.GetComponent<PlayerCameraFollow>();
                if (camFollow != null)
                {
                    camFollow.AttachCamera();
                }
            }
        };
    }

    void AssignLocalSceneObjectsToMatch(string sceneName, string roomId)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        if (!scene.isLoaded) return;

        GameObject[] rootObjects = scene.GetRootGameObjects();
        foreach (GameObject root in rootObjects)
        {
            NetworkIdentity[] identities = root.GetComponentsInChildren<NetworkIdentity>(true);
            foreach (NetworkIdentity identity in identities)
            {
                NetworkMatch match = identity.GetComponent<NetworkMatch>();
                if (match != null)
                {
                    match.matchId = roomId.ToGuid();
                }
            }
        }
    }

    void OnRoomInfoUpdate(RoomInfoMessage msg)
    {
        currentRoomId = msg.roomId;
        currentPlayerCount = msg.playerCount;
        currentMaxPlayers = msg.maxPlayers;
        UpdateStatus();
    }
}