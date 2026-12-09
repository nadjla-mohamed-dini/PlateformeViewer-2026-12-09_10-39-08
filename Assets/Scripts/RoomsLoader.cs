using System;
using UnityEngine;


[Serializable]
public class RoomData
{
    public string id;
    public string name;
    public string email;
    public string type;
    public int capacity;
    public string building;
    public string floor;
    public string category;
    public string[] features;
    public string generatedResourceName;
}

//  JSON
[Serializable]
public class RoomsFile
{
    public string exportDate;
    public int totalRooms;
    public RoomData[] rooms;
}

// script rooms
public class RoomsLoader : MonoBehaviour
{
    [SerializeField] private TextAsset roomsJson;

    void Start()
    {
        LoadRooms();
    }

    void LoadRooms()
    {
        if (roomsJson == null)
        {
            Debug.LogError("JSON file is not assigned!");
            return;
        }

        Debug.Log("JSON length: " + roomsJson.text.Length);
        Debug.Log("JSON beginning: " + roomsJson.text.Substring(0, Mathf.Min(300, roomsJson.text.Length)));
        RoomsFile data = JsonUtility.FromJson<RoomsFile>(roomsJson.text);

        if (data == null || data.rooms == null)
        {
            Debug.LogError("Could not read rooms from JSON!");
            return;
        }

        Debug.Log("Total rooms: " + data.totalRooms);

        foreach (RoomData room in data.rooms)
        {
            Debug.Log(
                "Room: " + room.name +
                " | Floor: " + room.floor +
                " | Capacity: " + room.capacity
            );
        }
    }
}
