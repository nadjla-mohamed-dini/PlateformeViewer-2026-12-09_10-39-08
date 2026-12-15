using System;

[Serializable]
public class ApiEventDto
{
    public string title;
    public string start;
    public string end;
    public string organizer;
}

[Serializable]
public class ApiBuildingRefDto
{
    public string id;
    public string name;
}

[Serializable]
public class ApiRoomSummaryDto
{
    public string code;
    public string name;
    public ApiBuildingRefDto building;
    public string floor;
    public int capacity;
    public string type;
    public string status;
    public ApiEventDto current_event;
    public ApiEventDto next_event;
}

[Serializable]
public class ApiRoomsListResponse
{
    public string timestamp;
    public int count;
    public ApiRoomSummaryDto[] rooms;
}
