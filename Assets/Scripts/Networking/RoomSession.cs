using System.Collections.Generic;
using Mirror;

[System.Serializable]
public class RoomSession
{
    public string roomId;
    public int maxPlayers;
    public List<NetworkConnectionToClient> currentPlayers = new List<NetworkConnectionToClient>();

    public RoomSession(string id, int max)
    {
        roomId = id;
        maxPlayers = max;
    }
}