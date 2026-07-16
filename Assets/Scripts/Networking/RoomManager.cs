using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class RoomManager : NetworkBehaviour
{
    public Dictionary<string, RoomSession> activeRooms = new Dictionary<string, RoomSession>();

    public bool TryJoinRoom(string targetRoomId, NetworkConnectionToClient conn)
    {
        if (activeRooms.TryGetValue(targetRoomId, out RoomSession room))
        {
            if (room.currentPlayers.Count >= room.maxPlayers)
            {
                Debug.LogWarning($"Room '{targetRoomId}' is full. Rejecting connection {conn.connectionId}.");
                return false;
            }

            room.currentPlayers.Add(conn);

            // Guard: only assign matchId if this connection actually has a spawned identity
            if (conn.identity != null)
            {
                conn.identity.GetComponent<NetworkMatch>().matchId = targetRoomId.ToGuid();
            }

            Debug.Log($"Connection {conn.connectionId} joined room '{targetRoomId}'.");
            return true;
        }

        Debug.LogWarning($"Room '{targetRoomId}' does not exist.");
        return false;
    }
    // public bool TryJoinRoom(string targetRoomId, NetworkConnectionToClient conn)
    // {
    //     if (activeRooms.TryGetValue(targetRoomId, out RoomSession room))
    //     {
    //         if (room.currentPlayers.Count >= room.maxPlayers)
    //         {
    //             Debug.LogWarning($"Room '{targetRoomId}' is full. Rejecting connection {conn.connectionId}.");
    //             return false;
    //         }

    //         room.currentPlayers.Add(conn);
    //         conn.identity.GetComponent<NetworkMatch>().matchId = targetRoomId.ToGuid();
    //         Debug.Log($"Connection {conn.connectionId} joined room '{targetRoomId}'.");
    //         return true;
    //     }

    //     Debug.LogWarning($"Room '{targetRoomId}' does not exist.");
    //     return false;
    // }
}