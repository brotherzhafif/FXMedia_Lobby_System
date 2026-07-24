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
        NetworkServer.RegisterHandler<LeaveRoomMessage>(OnServerReceiveLeaveRoom);
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        if (roomManager != null)
        {
            roomManager.LeaveRoom(conn);
        }
        base.OnServerDisconnect(conn);
    }

    void OnServerReceiveLeaveRoom(NetworkConnectionToClient conn, LeaveRoomMessage msg)
    {
        if (roomManager != null)
        {
            roomManager.LeaveRoom(conn, msg.roomId);
        }
    }

    void OnServerReceiveCreateRoom(NetworkConnectionToClient conn, CreateRoomMessage msg)
    {
        Debug.Log($"Server received CreateRoomMessage: roomId={msg.requestedRoomId}, limit={msg.playerLimit}, scene={msg.sceneName}");

        bool isNewRoom = !roomManager.activeRooms.ContainsKey(msg.requestedRoomId);

        if (isNewRoom)
        {
            RoomSession newRoom = new RoomSession(msg.requestedRoomId, msg.playerLimit, msg.sceneName);
            roomManager.activeRooms.Add(msg.requestedRoomId, newRoom);
            Debug.Log($"Room '{msg.requestedRoomId}' created with limit {msg.playerLimit}.");
        }

        bool joined = roomManager.TryJoinRoom(msg.requestedRoomId, conn);

        if (!joined)
        {
            conn.Send(new RoomJoinFailedMessage { reason = "Could not join the room you just created." });
            return;
        }

        conn.Send(new RoomJoinSuccessMessage { roomId = msg.requestedRoomId });

        if (roomManager.activeRooms.TryGetValue(msg.requestedRoomId, out RoomSession r))
        {
            BroadcastRoomInfo(r);
        }

        if (isNewRoom)
        {
            roomManager.LoadLevelForRoom(msg.requestedRoomId, msg.sceneName);
        }
        else
        {
            conn.Send(new LoadAdditiveSceneMessage { sceneName = msg.sceneName });
        }
    }

    void OnServerReceiveJoinRoom(NetworkConnectionToClient conn, JoinRoomMessage msg)
    {
        bool success = roomManager.TryJoinRoom(msg.targetRoomId, conn);

        if (!success)
        {
            conn.Send(new RoomJoinFailedMessage { reason = "Room is full or does not exist." });
            return;
        }

        conn.Send(new RoomJoinSuccessMessage { roomId = msg.targetRoomId });

        if (roomManager.activeRooms.TryGetValue(msg.targetRoomId, out RoomSession room))
        {
            BroadcastRoomInfo(room);
            conn.Send(new LoadAdditiveSceneMessage { sceneName = room.sceneName });
        }
    }

    void BroadcastRoomInfo(RoomSession room)
    {
        RoomInfoMessage infoMsg = new RoomInfoMessage
        {
            roomId = room.roomId,
            playerCount = room.currentPlayers.Count,
            maxPlayers = room.maxPlayers
        };

        foreach (NetworkConnectionToClient c in room.currentPlayers)
        {
            c.Send(infoMsg);
        }
    }
}