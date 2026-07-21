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
}