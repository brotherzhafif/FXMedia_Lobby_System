using Mirror;
using UnityEngine;

public class CustomNetworkManager : NetworkManager
{
    public RoomManager roomManager; // drag RoomManagerHost di Inspector

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        Debug.Log("Player attempting to connect");
        base.OnServerAddPlayer(conn);
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        NetworkServer.RegisterHandler<CreateRoomMessage>(OnServerReceiveCreateRoom);
        NetworkServer.RegisterHandler<JoinRoomMessage>(OnServerReceiveJoinRoom);
    }

    void OnServerReceiveCreateRoom(NetworkConnectionToClient conn, CreateRoomMessage msg)
    {
        Debug.Log($"Server received CreateRoomMessage: roomId={msg.requestedRoomId}, limit={msg.playerLimit}");

        if (!roomManager.activeRooms.ContainsKey(msg.requestedRoomId))
        {
            RoomSession newRoom = new RoomSession(msg.requestedRoomId, msg.playerLimit);
            roomManager.activeRooms.Add(msg.requestedRoomId, newRoom);
            Debug.Log($"Room '{msg.requestedRoomId}' created with limit {msg.playerLimit}.");
        }
    }
    void OnServerReceiveJoinRoom(NetworkConnectionToClient conn, JoinRoomMessage msg)
    {
        bool success = roomManager.TryJoinRoom(msg.targetRoomId, conn);

        if (!success)
        {
            conn.Send(new RoomJoinFailedMessage { reason = "Room is full or does not exist." });
        }
        else
        {
            conn.Send(new RoomJoinSuccessMessage { roomId = msg.targetRoomId });
        }
    }
}