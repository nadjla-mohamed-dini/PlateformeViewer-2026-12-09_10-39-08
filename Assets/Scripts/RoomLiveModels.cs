using System;

[Serializable]
public class RoomLiveEntry
{
    public string roomCode;
    public bool isOccupied;
    public string currentEvent;
    public string nextEvent;
}

[Serializable]
public class RoomLiveFile
{
    public RoomLiveEntry[] rooms;
}
