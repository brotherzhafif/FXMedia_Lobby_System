using Mirror;
using UnityEngine;
using TMPro;

public class LobbyUIHandler : MonoBehaviour
{
    public TMP_InputField roomNameInput;
    public TMP_Text roomFullErrorText;


    public void OnCreateRoomClicked()
    {
        NetworkClient.Send(new CreateRoomMessage
        {
            requestedRoomId = roomNameInput.text,
            playerLimit = 4
        });
        Debug.Log($"Sent CreateRoomMessage for room: {roomNameInput.text}");
    }

    public void OnJoinRoomClicked()
    {
        NetworkClient.Send(new JoinRoomMessage
        {
            targetRoomId = roomNameInput.text
        });
        Debug.Log($"Sent JoinRoomMessage for room: {roomNameInput.text}");
    }

    void Start()
    {
        NetworkClient.RegisterHandler<RoomJoinFailedMessage>(OnRoomJoinFailed);
        NetworkClient.RegisterHandler<RoomJoinSuccessMessage>(OnRoomJoinSuccess);
        roomFullErrorText.gameObject.SetActive(false);
    }

    void OnRoomJoinSuccess(RoomJoinSuccessMessage msg)
    {
        roomFullErrorText.gameObject.SetActive(false);
        Debug.Log($"Successfully joined room: {msg.roomId}");
    }

    void OnRoomJoinFailed(RoomJoinFailedMessage msg)
    {
        roomFullErrorText.gameObject.SetActive(true);
        Debug.Log($"Join failed: {msg.reason}");
    }
}