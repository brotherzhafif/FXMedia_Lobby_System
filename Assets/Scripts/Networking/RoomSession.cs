using System.Collections.Generic;
using Mirror;

[System.Serializable]
public class RoomSession
{
    public string roomId;
    public int maxPlayers;
    public string sceneName;
    public List<NetworkConnectionToClient> currentPlayers = new List<NetworkConnectionToClient>();

    public RoomSession(string id, int max, string scene)
    {
        roomId = id;
        maxPlayers = max;
        sceneName = scene;
    }
}