using UnityEngine;
using Mirror;

public class RoomManagerTest : MonoBehaviour
{
    public RoomManager roomManager;

    void Start()
    {
        // Setup: room capped at 4 players
        RoomSession testRoom = new RoomSession("test-room", 4);
        roomManager.activeRooms.Add("test-room", testRoom);

        // Simulate 5 mock connections trying to join
        for (int i = 1; i <= 5; i++)
        {
            NetworkConnectionToClient mockConn = new NetworkConnectionToClient(i);
            bool joined = roomManager.TryJoinRoom("test-room", mockConn);
            Debug.Log($"Mock connection {i} join result: {joined}");
        }
    }
}