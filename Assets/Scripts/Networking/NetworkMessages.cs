using Mirror;

public struct CreateRoomMessage : NetworkMessage
{
    public string requestedRoomId;
    public int playerLimit;
}

public struct JoinRoomMessage : NetworkMessage
{
    public string targetRoomId;
}

public struct RoomJoinFailedMessage : NetworkMessage
{
    public string reason;
}

public struct RoomJoinSuccessMessage : NetworkMessage
{
    public string roomId;
}