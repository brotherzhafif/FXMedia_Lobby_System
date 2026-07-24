using Mirror;

public struct CreateRoomMessage : NetworkMessage
{
    public string requestedRoomId;
    public int playerLimit;
    public string sceneName;
}

public struct JoinRoomMessage : NetworkMessage
{
    public string targetRoomId;
}

public struct LeaveRoomMessage : NetworkMessage
{
    public string roomId;
}

public struct RoomJoinFailedMessage : NetworkMessage
{
    public string reason;
}

public struct RoomJoinSuccessMessage : NetworkMessage
{
    public string roomId;
}

public struct RoomInfoMessage : NetworkMessage
{
    public string roomId;
    public int playerCount;
    public int maxPlayers;
}

public struct LoadAdditiveSceneMessage : NetworkMessage
{
    public string sceneName;
}

public struct UnloadAdditiveSceneMessage : NetworkMessage
{
    public string sceneName;
}