using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(
    fileName = "RoomsDatabase",
    menuName = "Plateforme Viewer/Rooms Database"
)]
public class RoomsDatabaseSO : ScriptableObject
{
    [SerializeField] private string exportDate;
    [SerializeField] private int totalRooms;
    [SerializeField] private List<RoomData> rooms = new List<RoomData>();

    public string ExportDate => exportDate;
    public int TotalRooms => totalRooms;
    public int RoomCount => rooms.Count;

    public void SetData(RoomsFile data)
    {
        if (data == null) return;

        exportDate = data.exportDate;
        totalRooms = data.totalRooms;

        rooms = data.rooms != null
            ? new List<RoomData>(data.rooms)
            : new List<RoomData>();
    }

    public RoomData GetRoomById(string id)
    {
        return rooms.Find(room => room != null && room.id == id);
    }

    public RoomData GetRoomAt(int index)
    {
        if (index < 0 || index >= rooms.Count)
            return null;

        return rooms[index];
    }
}
