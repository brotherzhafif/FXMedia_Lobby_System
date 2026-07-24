using System;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    public void LeaveRoom(NetworkConnectionToClient conn, string roomId = null)
    {
        string foundRoomId = roomId;
        RoomSession targetRoom = null;

        if (!string.IsNullOrEmpty(foundRoomId) && activeRooms.TryGetValue(foundRoomId, out targetRoom))
        {
            // Room ditemukan via ID
        }
        else
        {
            // Cari room manual dari list player connection
            foreach (var kvp in activeRooms)
            {
                if (kvp.Value.currentPlayers.Contains(conn))
                {
                    foundRoomId = kvp.Key;
                    targetRoom = kvp.Value;
                    break;
                }
            }
        }

        if (targetRoom == null) return;

        // 1. Keluarkan player dari list room
        targetRoom.currentPlayers.Remove(conn);

        // 2. Clear matchId pada player connection
        if (conn.identity != null)
        {
            NetworkMatch match = conn.identity.GetComponent<NetworkMatch>();
            if (match != null) match.matchId = Guid.Empty;
        }

        Debug.Log($"Connection {conn.connectionId} left room '{foundRoomId}'. Remaining players: {targetRoom.currentPlayers.Count}");

        // 3. Informasikan jumlah player baru ke sisa player di dalam room
        foreach (NetworkConnectionToClient remainingConn in targetRoom.currentPlayers)
        {
            remainingConn.Send(new RoomInfoMessage
            {
                roomId = targetRoom.roomId,
                playerCount = targetRoom.currentPlayers.Count,
                maxPlayers = targetRoom.maxPlayers
            });
        }

        // 4. JIKA KOSONG (0 Player) -> HAPUS ROOM & UNLOAD SCENE DI SERVER
        if (targetRoom.currentPlayers.Count == 0)
        {
            Debug.Log($"Room '{foundRoomId}' has 0 players. Deleting room and unloading scene '{targetRoom.sceneName}' on Server.");

            Scene scene = SceneManager.GetSceneByName(targetRoom.sceneName);
            if (scene.isLoaded)
            {
                // Despawn network objects di scene tersebut sebelum unload
                GameObject[] rootObjects = scene.GetRootGameObjects();
                foreach (GameObject root in rootObjects)
                {
                    NetworkIdentity[] identities = root.GetComponentsInChildren<NetworkIdentity>(true);
                    foreach (NetworkIdentity identity in identities)
                    {
                        if (identity.netId != 0) NetworkServer.UnSpawn(identity.gameObject);
                    }
                }

                SceneManager.UnloadSceneAsync(targetRoom.sceneName);
            }

            activeRooms.Remove(foundRoomId);
        }
    }

    public void LoadLevelForRoom(string roomId, string sceneName)
    {
        if (!activeRooms.TryGetValue(roomId, out RoomSession room))
        {
            Debug.LogWarning($"Cannot load level: room '{roomId}' does not exist.");
            return;
        }

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        op.completed += (asyncOp) =>
        {
            Debug.Log($"Server: level '{sceneName}' loaded additively for room '{roomId}'.");

            AssignSceneObjectsToMatch(sceneName, roomId);

            foreach (NetworkConnectionToClient conn in room.currentPlayers)
            {
                conn.Send(new LoadAdditiveSceneMessage { sceneName = sceneName });
            }
        };
    }

    public void AssignSceneObjectsToMatch(string sceneName, string roomId)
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

                // Objek di scene additive di-Spawn oleh NetworkServer (menggunakan netId == 0 sebagai pengecekan)
                if (identity.netId == 0 && NetworkServer.active)
                {
                    NetworkServer.Spawn(identity.gameObject);
                }
            }
        }
    }
}