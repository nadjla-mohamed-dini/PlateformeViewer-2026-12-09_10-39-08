using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RoomContainerBinding
{
    public string objectName;
    public string roomId;
    public string roomName;
}

/// <summary>
/// Relie les salles chargées aux objets 3D (RoomMarker)
/// et applique une couleur selon la disponibilité.
/// </summary>
public class RoomVisualManager : MonoBehaviour
{
    private static readonly Color DisponibleColor = new Color(0.22f, 0.62f, 0.42f, 0.85f);
    private static readonly Color OccupeColor = new Color(0.76f, 0.32f, 0.30f, 0.85f);
    private static readonly Color UnknownColor = new Color(0.45f, 0.48f, 0.52f, 0.85f);

    [SerializeField] private RoomsLoader roomsLoader;
    [SerializeField] private RoomDisplayManager roomDisplayManager;
    [Tooltip("Parent des conteneurs dans la maquette (ex. Shipping Container).")]
    [SerializeField] private Transform containersRoot;
    [Tooltip("Correspondance Conteneur 3D ↔ ID de salle JSON.")]
    [SerializeField] private List<RoomContainerBinding> containerBindings = new List<RoomContainerBinding>();

    private readonly Dictionary<string, RoomMarker> markersById = new Dictionary<string, RoomMarker>();
    private RoomsDatabaseSO database;
    private string selectedRoomId;

    private void Awake()
    {
        if (roomsLoader == null)
            roomsLoader = GetComponent<RoomsLoader>();

        if (roomsLoader == null)
            roomsLoader = FindAnyObjectByType<RoomsLoader>();

        if (roomDisplayManager == null)
            roomDisplayManager = GetComponent<RoomDisplayManager>();

        if (roomDisplayManager == null)
            roomDisplayManager = FindAnyObjectByType<RoomDisplayManager>();

        EnsureDefaultBindings();
        DestroyTemporaryPlaceholders();
    }

    private void EnsureDefaultBindings()
    {
        if (containerBindings != null && containerBindings.Count > 0)
            return;

        containerBindings = new List<RoomContainerBinding>
        {
            new RoomContainerBinding { objectName = "Container 1", roomId = "33485699362", roomName = "Vert-01" },
            new RoomContainerBinding { objectName = "Container 2", roomId = "33585699906", roomName = "Vert-02" },
            new RoomContainerBinding { objectName = "Container 3", roomId = "33685699358", roomName = "Vert-03" },
            new RoomContainerBinding { objectName = "Container 4", roomId = "33785699567", roomName = "Vert-04" },
            new RoomContainerBinding { objectName = "Container 5", roomId = "33885700872", roomName = "Vert-05" },
            new RoomContainerBinding { objectName = "Container 6", roomId = "33986377345", roomName = "Vert-06" },
            new RoomContainerBinding { objectName = "Container 7", roomId = "34086377282", roomName = "Vert-07" },
            new RoomContainerBinding { objectName = "Container 8", roomId = "34186377502", roomName = "Vert-08" },
            new RoomContainerBinding { objectName = "Container 9", roomId = "37986377129", roomName = "Vert-09" },
            new RoomContainerBinding { objectName = "Container 10", roomId = "36486377801", roomName = "Vert-10" },
            new RoomContainerBinding { objectName = "Container 11", roomId = "486993700", roomName = "Bleu-11" },
            new RoomContainerBinding { objectName = "Container 12", roomId = "586993816", roomName = "Bleu-12" },
            new RoomContainerBinding { objectName = "Container 13", roomId = "686993984", roomName = "Bleu-13" },
            new RoomContainerBinding { objectName = "Container 14", roomId = "786993953", roomName = "Bleu-14" },
            new RoomContainerBinding { objectName = "Container 15", roomId = "71386993218", roomName = "Bleu-15" },
            new RoomContainerBinding { objectName = "Container 16", roomId = "71287669780", roomName = "Bleu-16" },
            new RoomContainerBinding { objectName = "Container 17", roomId = "71187669474", roomName = "Bleu-17" },
            new RoomContainerBinding { objectName = "Container 18", roomId = "71087669857", roomName = "Bleu-18" },
            new RoomContainerBinding { objectName = "Container 19", roomId = "70987669307", roomName = "Bleu-19" },
            new RoomContainerBinding { objectName = "Container 20", roomId = "68787669592", roomName = "Bleu-20" },
            new RoomContainerBinding { objectName = "Container 21", roomId = "83388196943", roomName = "Rouge-21" },
            new RoomContainerBinding { objectName = "Container 22", roomId = "74388196755", roomName = "Rouge-22" },
        };
    }

    private void OnEnable()
    {
        if (roomsLoader != null)
            roomsLoader.RoomsLoaded += HandleRoomsLoaded;

        if (roomDisplayManager != null)
            roomDisplayManager.RoomSelected += HandleRoomSelected;
    }

    private void OnDisable()
    {
        if (roomsLoader != null)
            roomsLoader.RoomsLoaded -= HandleRoomsLoaded;

        if (roomDisplayManager != null)
            roomDisplayManager.RoomSelected -= HandleRoomSelected;
    }

    private void Start()
    {
        if (roomsLoader != null && roomsLoader.Database != null)
            HandleRoomsLoaded(roomsLoader.Database);
    }

    private void HandleRoomsLoaded(RoomsDatabaseSO loaded)
    {
        database = loaded;
        RefreshMarkers();
        ApplyAllColors();
    }

    private void HandleRoomSelected(RoomData room)
    {
        selectedRoomId = room != null ? room.id : null;
        ApplyAllColors();
    }

    private void RefreshMarkers()
    {
        markersById.Clear();
        DestroyTemporaryPlaceholders();

        if (containersRoot == null)
        {
            GameObject shipping = GameObject.Find("Shipping Container");
            if (shipping != null)
                containersRoot = shipping.transform;
        }

        int linked = 0;
        int missing = 0;

        for (int i = 0; i < containerBindings.Count; i++)
        {
            RoomContainerBinding binding = containerBindings[i];
            if (binding == null || string.IsNullOrEmpty(binding.objectName) || string.IsNullOrEmpty(binding.roomId))
                continue;

            Transform target = FindContainerTransform(binding.objectName);
            if (target == null)
            {
                missing++;
                Debug.LogWarning("Container not found: " + binding.objectName);
                continue;
            }

            RoomMarker marker = target.GetComponent<RoomMarker>();
            if (marker == null)
                marker = target.gameObject.AddComponent<RoomMarker>();

            marker.SetRoomId(binding.roomId);

            EnsureClickable(target.gameObject, binding.roomId);

            if (markersById.ContainsKey(binding.roomId))
            {
                Debug.LogWarning("Duplicate room id in bindings: " + binding.roomId);
                continue;
            }

            markersById.Add(binding.roomId, marker);
            linked++;
        }

        Debug.Log(
            "Containers linked: " + linked +
            " | missing objects: " + missing +
            " | rooms in database: " + (database != null ? database.RoomCount : 0)
        );
    }

    private Transform FindContainerTransform(string objectName)
    {
        if (containersRoot != null)
        {
            Transform child = FindChildRecursive(containersRoot, objectName);
            if (child != null)
                return child;
        }

        GameObject found = GameObject.Find(objectName);
        return found != null ? found.transform : null;
    }

    private static Transform FindChildRecursive(Transform parent, string objectName)
    {
        if (NamesMatch(parent.name, objectName))
            return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform found = FindChildRecursive(parent.GetChild(i), objectName);
            if (found != null)
                return found;
        }

        return null;
    }

    private static bool NamesMatch(string actual, string expected)
    {
        if (string.IsNullOrEmpty(actual) || string.IsNullOrEmpty(expected))
            return false;

        return string.Equals(actual.Trim(), expected.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private void EnsureClickable(GameObject target, string roomId)
    {
        if (target.GetComponent<Collider>() == null)
        {
            MeshFilter filter = target.GetComponent<MeshFilter>();
            if (filter != null && filter.sharedMesh != null)
            {
                MeshCollider meshCollider = target.AddComponent<MeshCollider>();
                meshCollider.sharedMesh = filter.sharedMesh;
            }
            else
            {
                target.AddComponent<BoxCollider>();
            }
        }

        RoomMarkerClick click = target.GetComponent<RoomMarkerClick>();
        if (click == null)
            click = target.AddComponent<RoomMarkerClick>();

        click.Setup(roomId, roomDisplayManager);
    }

    private void ApplyAllColors()
    {
        if (database == null)
            return;

        int painted = 0;

        for (int i = 0; i < database.RoomCount; i++)
        {
            RoomData room = database.GetRoomAt(i);
            if (room == null || string.IsNullOrEmpty(room.id))
                continue;

            if (!markersById.TryGetValue(room.id, out RoomMarker marker) || marker == null)
                continue;

            bool highlight = room.id == selectedRoomId;
            marker.ApplyAvailabilityColor(StatusColor(room.availability), highlight);
            painted++;
        }

        Debug.Log("Containers colored: " + painted);
    }

    private static void DestroyTemporaryPlaceholders()
    {
        GameObject placeholders = GameObject.Find("RoomMarkers");
        if (placeholders != null)
            Destroy(placeholders);
    }

    private static Color StatusColor(string availability)
    {
        if (availability == "disponible")
            return DisponibleColor;

        if (availability == "occupé")
            return OccupeColor;

        return UnknownColor;
    }
}

public class RoomMarkerClick : MonoBehaviour
{
    private string roomId;
    private RoomDisplayManager displayManager;

    public void Setup(string id, RoomDisplayManager manager)
    {
        roomId = id;
        displayManager = manager;
    }

    private void OnMouseDown()
    {
        if (displayManager == null || string.IsNullOrEmpty(roomId))
            return;

        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            return;

        displayManager.SelectRoomById(roomId);
    }
}
