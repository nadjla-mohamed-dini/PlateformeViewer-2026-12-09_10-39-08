using System;
using UnityEngine;

public class RoomsLoader : MonoBehaviour
{
    [SerializeField] private MonoBehaviour dataSourceComponent;
    [SerializeField] private RoomsDatabaseSO databaseTemplate;

    private RoomsDatabaseSO runtimeDatabase;
    private IRoomsDataSource dataSource;

    public RoomsDatabaseSO Database => runtimeDatabase;
    public event Action<RoomsDatabaseSO> RoomsLoaded;

    private void Awake()
    {
        if (FindAnyObjectByType<RoomDisplayManager>() == null)
            gameObject.AddComponent<RoomDisplayManager>();

        if (FindAnyObjectByType<RoomVisualManager>() == null)
            gameObject.AddComponent<RoomVisualManager>();
    }

    private void Start()
    {
        dataSource = dataSourceComponent as IRoomsDataSource;

        if (dataSource == null)
        {
            Debug.LogError("Invalid data source!");
            return;
        }

        StartCoroutine(
            dataSource.GetRooms(OnRoomsLoaded, OnLoadError)
        );
    }

    private void OnRoomsLoaded(RoomsFile data)
    {
        if (data == null || data.rooms == null || data.rooms.Length == 0)
        {
            Debug.LogError("No rooms received!");
            return;
        }

        if (data.totalRooms != data.rooms.Length)
        {
            Debug.LogWarning("Room count mismatch!");
        }

        runtimeDatabase = databaseTemplate != null
            ? Instantiate(databaseTemplate)
            : ScriptableObject.CreateInstance<RoomsDatabaseSO>();

        runtimeDatabase.name = "Runtime Rooms Database";
        runtimeDatabase.SetData(data);

        Debug.Log("Rooms loaded: " + runtimeDatabase.RoomCount);

        int availableCount = 0;
        int occupiedCount = 0;
        int missingCount = 0;

        for (int i = 0; i < runtimeDatabase.RoomCount; i++)
        {
            RoomData room = runtimeDatabase.GetRoomAt(i);

            if (room == null)
                continue;

            if (room.availability == "disponible")
                availableCount++;
            else if (room.availability == "occupé")
                occupiedCount++;
            else
            {
                missingCount++;
                Debug.LogWarning("Missing availability: " + room.name);
            }

            Debug.Log(
                "Room: " + room.name +
                " | Floor: " + room.floor +
                " | Capacity: " + room.capacity +
                " | Availability: " + room.availability
            );
        }

        Debug.Log(
            "Availability in database — disponible: " + availableCount +
            " | occupé: " + occupiedCount +
            " | missing: " + missingCount
        );

        RoomsLoaded?.Invoke(runtimeDatabase);
    }

    private void OnLoadError(string error)
    {
        Debug.LogError("Rooms loading failed: " + error);
    }
}


//avant api

//using System;
//using UnityEngine;

//public class RoomsLoader : MonoBehaviour
//{
//    [SerializeField] private TextAsset roomsJson;
//    [SerializeField] private RoomsDatabaseSO databaseTemplate;

//    private RoomsDatabaseSO runtimeDatabase;

//    public RoomsDatabaseSO Database => runtimeDatabase;

//    private void Start()
//    {
//        LoadRooms();
//    }

//    public void LoadRooms()
//    {
//        if (roomsJson == null)
//        {
//            Debug.LogError("JSON file is not assigned!");
//            return;
//        }

//        RoomsFile data;

//        try
//        {
//            data = JsonUtility.FromJson<RoomsFile>(roomsJson.text);
//        }
//        catch (Exception exception)
//        {
//            Debug.LogError("JSON parsing error: " + exception.Message);
//            return;
//        }

//        if (data == null || data.rooms == null)
//        {
//            Debug.LogError("Could not read rooms from JSON!");
//            return;
//        }

//        if (data.rooms.Length == 0)
//        {
//            Debug.LogError("JSON contains no rooms!");
//            return;
//        }

//        if (data.totalRooms != data.rooms.Length)
//        {
//            Debug.LogWarning(
//                "Declared room count does not match actual room count!"
//            );
//        }

//        runtimeDatabase = databaseTemplate != null
//            ? Instantiate(databaseTemplate)
//            : ScriptableObject.CreateInstance<RoomsDatabaseSO>();

//        runtimeDatabase.name = "Runtime Rooms Database";
//        runtimeDatabase.SetData(data);

//        Debug.Log("Rooms loaded: " + runtimeDatabase.RoomCount);

//        for (int i = 0; i < runtimeDatabase.RoomCount; i++)
//        {
//            RoomData room = runtimeDatabase.GetRoomAt(i);

//            if (room == null)
//                continue;

//            Debug.Log(
//                "Room: " + room.name +
//                " | Floor: " + room.floor +
//                " | Capacity: " + room.capacity
//            );
//        }
//    }
//}


//premier version 

//using System;
//using UnityEngine;


//[Serializable]
//public class RoomData
//{
//    public string id;
//    public string name;
//    public string email;
//    public string type;
//    public int capacity;
//    public string building;
//    public string floor;
//    public string category;
//    public string[] features;
//    public string generatedResourceName;
//}

////  JSON
//[Serializable]
//public class RoomsFile
//{
//    public string exportDate;
//    public int totalRooms;
//    public RoomData[] rooms;
//}

//// script rooms
//public class RoomsLoader : MonoBehaviour
//{
//    [SerializeField] private TextAsset roomsJson;

//    void Start()
//    {
//        LoadRooms();
//    }

//    void LoadRooms()
//    {
//        if (roomsJson == null)
//        {
//            Debug.LogError("JSON file is not assigned!");
//            return;
//        }

//        Debug.Log("JSON length: " + roomsJson.text.Length);
//        Debug.Log("JSON beginning: " + roomsJson.text.Substring(0, Mathf.Min(300, roomsJson.text.Length)));
//        RoomsFile data = JsonUtility.FromJson<RoomsFile>(roomsJson.text);

//        if (data == null || data.rooms == null)
//        {
//            Debug.LogError("Could not read rooms from JSON!");
//            return;
//        }

//        Debug.Log("Total rooms: " + data.totalRooms);

//        foreach (RoomData room in data.rooms)
//        {
//            Debug.Log(
//                "Room: " + room.name +
//                " | Floor: " + room.floor +
//                " | Capacity: " + room.capacity
//            );
//        }
//    }
//}
