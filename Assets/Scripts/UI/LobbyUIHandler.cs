using Mirror;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LobbyUIHandler : MonoBehaviour
{
    public TMP_InputField roomNameInput;
    public TMP_Text roomFullErrorText;
    public TMP_Text statusText;

    public string selectedZone = "Zone_Level_Alpha";
    private string currentRoomId = "-";
    private int currentPlayerCount = 0;
    private int currentMaxPlayers = 0;
    private bool isConnected = false;

    void Start()
    {
        NetworkClient.RegisterHandler<RoomJoinFailedMessage>(OnRoomJoinFailed);
        NetworkClient.RegisterHandler<RoomJoinSuccessMessage>(OnRoomJoinSuccess);
        NetworkClient.RegisterHandler<LoadAdditiveSceneMessage>(OnLoadAdditiveScene);
        NetworkClient.RegisterHandler<RoomInfoMessage>(OnRoomInfoUpdate);
        roomFullErrorText.gameObject.SetActive(false);
        UpdateStatus();
    }

    void Update()
    {
        // Simple polling just for connection state, cheap enough for UI text
        bool nowConnected = NetworkClient.isConnected;
        if (nowConnected != isConnected)
        {
            isConnected = nowConnected;
            UpdateStatus();
        }
    }

    void UpdateStatus()
    {
        statusText.text =
            $"Connected: {isConnected}\n" +
            $"Selected Zone: {selectedZone}\n" +
            $"Current Room: {currentRoomId}\n" +
            $"Players: {currentPlayerCount}/{currentMaxPlayers}";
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
        NetworkClient.Send(new CreateRoomMessage
        {
            requestedRoomId = roomNameInput.text,
            playerLimit = 4,
            sceneName = selectedZone
        });
        Debug.Log($"Sent CreateRoomMessage for room: {roomNameInput.text}, zone: {selectedZone}");
    }

    public void OnJoinRoomClicked()
    {
        NetworkClient.Send(new JoinRoomMessage { targetRoomId = roomNameInput.text });
        Debug.Log($"Sent JoinRoomMessage for room: {roomNameInput.text}");
    }

    void OnRoomJoinFailed(RoomJoinFailedMessage msg)
    {
        roomFullErrorText.gameObject.SetActive(true);
        Debug.Log($"Join failed: {msg.reason}");
    }

    void OnRoomJoinSuccess(RoomJoinSuccessMessage msg)
    {
        roomFullErrorText.gameObject.SetActive(false);
        currentRoomId = msg.roomId;
        UpdateStatus();
        Debug.Log($"Successfully joined room: {msg.roomId}");
    }

    void OnLoadAdditiveScene(LoadAdditiveSceneMessage msg)
    {
        Debug.Log($"Client: loading additive scene '{msg.sceneName}'.");
        SceneManager.LoadSceneAsync(msg.sceneName, LoadSceneMode.Additive);
    }

    void OnRoomInfoUpdate(RoomInfoMessage msg)
    {
        currentRoomId = msg.roomId;
        currentPlayerCount = msg.playerCount;
        currentMaxPlayers = msg.maxPlayers;
        UpdateStatus();
    }
}