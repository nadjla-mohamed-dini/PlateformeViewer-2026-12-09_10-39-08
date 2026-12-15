using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class RoomListRow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image background;
    private int index;
    private bool selected;
    private Color normalColor;
    private Color selectedColor;

    public int Index => index;

    public void Setup(int roomIndex, Color normal, Color selectedRow)
    {
        background = GetComponent<Image>();
        index = roomIndex;
        normalColor = normal;
        selectedColor = selectedRow;
        background.color = normalColor;
    }

    public void SetSelected(bool value)
    {
        selected = value;
        background.color = selected ? selectedColor : normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!selected)
            background.color = Color.Lerp(normalColor, Color.white, 0.14f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        background.color = selected ? selectedColor : normalColor;
    }
}

public class RoomDisplayManager : MonoBehaviour
{
    private static readonly Color PanelColor = new Color(0.10f, 0.12f, 0.16f, 0.94f);
    private static readonly Color CardColor = new Color(0.16f, 0.18f, 0.23f, 1f);
    private static readonly Color RowColor = new Color(0.14f, 0.16f, 0.20f, 1f);
    private static readonly Color SelectedRowColor = new Color(0.22f, 0.30f, 0.40f, 1f);
    private static readonly Color LabelColor = new Color(0.68f, 0.73f, 0.80f, 1f);
    private static readonly Color DisponibleColor = new Color(0.22f, 0.62f, 0.42f, 1f);
    private static readonly Color OccupeColor = new Color(0.76f, 0.32f, 0.30f, 1f);
    private static readonly Color UnknownColor = new Color(0.40f, 0.43f, 0.48f, 1f);

    [SerializeField] private RoomsLoader roomsLoader;

    public event Action<RoomData> RoomSelected;

    private Font font;
    private Sprite whiteSprite;
    private bool interfaceReady;

    private Text floorValue;
    private Text capacityValue;
    private Text typeValue;
    private Text currentEventValue;
    private Text nextEventValue;
    private Text statusValue;
    private Text nameValue;
    private Text countLabel;
    private Image statusBadge;
    private RectTransform listContent;
    private RoomsDatabaseSO database;
    private int selectedIndex = -1;

    private void Awake()
    {
        if (roomsLoader == null)
            roomsLoader = GetComponent<RoomsLoader>();

        if (roomsLoader == null)
            roomsLoader = FindAnyObjectByType<RoomsLoader>();
    }

    private void OnEnable()
    {
        if (roomsLoader != null)
            roomsLoader.RoomsLoaded += HandleRoomsLoaded;
    }

    private void OnDisable()
    {
        if (roomsLoader != null)
            roomsLoader.RoomsLoaded -= HandleRoomsLoaded;
    }

    private void Start()
    {
        BuildInterface();

        if (roomsLoader != null && roomsLoader.Database != null)
            HandleRoomsLoaded(roomsLoader.Database);
    }

    private void HandleRoomsLoaded(RoomsDatabaseSO loaded)
    {
        database = loaded;

        if (!interfaceReady)
            return;

        RebuildList();

        if (database != null && database.RoomCount > 0)
            SelectRoom(0);
        else
            ShowRoom(null);
    }

    private void BuildInterface()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        Texture2D texture = Texture2D.whiteTexture;
        whiteSprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );

        EnsureEventSystem();

        GameObject canvasObject = new GameObject(
            "Room Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject panel = CreateImage("Room Panel", canvasObject.transform, PanelColor);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0f);
        panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 0.5f);
        panelRect.sizeDelta = new Vector2(400f, -40f);
        panelRect.anchoredPosition = new Vector2(20f, 0f);

        VerticalLayoutGroup panelLayout = panel.AddComponent<VerticalLayoutGroup>();
        panelLayout.padding = new RectOffset(18, 18, 18, 18);
        panelLayout.spacing = 12f;
        panelLayout.childAlignment = TextAnchor.UpperLeft;
        panelLayout.childControlWidth = true;
        panelLayout.childControlHeight = true;
        panelLayout.childForceExpandWidth = true;
        panelLayout.childForceExpandHeight = false;

        Text title = CreateText("Title", panel.transform, "Salles", 28, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
        SetPreferredHeight(title.gameObject, 36f);

        countLabel = CreateText("Count", panel.transform, "Chargement...", 14, FontStyle.Normal, LabelColor, TextAnchor.MiddleLeft);
        SetPreferredHeight(countLabel.gameObject, 20f);

        GameObject card = CreateImage("Room Card", panel.transform, CardColor);
        VerticalLayoutGroup cardLayout = card.AddComponent<VerticalLayoutGroup>();
        cardLayout.padding = new RectOffset(14, 14, 14, 14);
        cardLayout.spacing = 8f;
        cardLayout.childAlignment = TextAnchor.UpperLeft;
        cardLayout.childControlWidth = true;
        cardLayout.childControlHeight = true;
        cardLayout.childForceExpandWidth = true;
        cardLayout.childForceExpandHeight = false;
        SetPreferredHeight(card, 320f);

        nameValue = AddDetailRow(card.transform, "Nom");
        floorValue = AddDetailRow(card.transform, "Étage");
        capacityValue = AddDetailRow(card.transform, "Capacité");
        typeValue = AddDetailRow(card.transform, "Type");
        currentEventValue = AddDetailRow(card.transform, "Événement");
        nextEventValue = AddDetailRow(card.transform, "Prochain");

        GameObject badge = CreateImage("Status Badge", card.transform, UnknownColor);
        SetPreferredHeight(badge, 40f);
        statusBadge = badge.GetComponent<Image>();
        statusBadge.raycastTarget = false;
        statusValue = CreateText("Status", badge.transform, "—", 16, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        Stretch(statusValue.rectTransform);

        Text listTitle = CreateText("List Title", panel.transform, "Choisir une salle", 14, FontStyle.Bold, LabelColor, TextAnchor.MiddleLeft);
        SetPreferredHeight(listTitle.gameObject, 20f);

        GameObject scrollObject = new GameObject("Room List", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
        scrollObject.transform.SetParent(panel.transform, false);
        LayoutElement scrollLayout = scrollObject.GetComponent<LayoutElement>();
        scrollLayout.flexibleHeight = 1f;
        scrollLayout.minHeight = 180f;

        GameObject viewport = CreateImage("Viewport", scrollObject.transform, new Color(0f, 0f, 0f, 0.15f));
        Stretch(viewport.GetComponent<RectTransform>());
        viewport.AddComponent<RectMask2D>();

        GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        content.transform.SetParent(viewport.transform, false);
        listContent = content.GetComponent<RectTransform>();
        listContent.anchorMin = new Vector2(0f, 1f);
        listContent.anchorMax = new Vector2(1f, 1f);
        listContent.pivot = new Vector2(0.5f, 1f);
        listContent.anchoredPosition = Vector2.zero;
        listContent.sizeDelta = new Vector2(0f, 0f);

        VerticalLayoutGroup contentLayout = content.GetComponent<VerticalLayoutGroup>();
        contentLayout.spacing = 6f;
        contentLayout.childAlignment = TextAnchor.UpperLeft;
        contentLayout.childControlWidth = true;
        contentLayout.childControlHeight = true;
        contentLayout.childForceExpandWidth = true;
        contentLayout.childForceExpandHeight = false;

        ContentSizeFitter fitter = content.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = scrollObject.GetComponent<ScrollRect>();
        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = listContent;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30f;

        interfaceReady = true;
        ShowRoom(null);
    }

    private void RebuildList()
    {
        for (int i = listContent.childCount - 1; i >= 0; i--)
            Destroy(listContent.GetChild(i).gameObject);

        selectedIndex = -1;

        if (database == null)
        {
            countLabel.text = "Aucune salle";
            return;
        }

        countLabel.text = database.RoomCount + " salles";

        for (int i = 0; i < database.RoomCount; i++)
        {
            RoomData room = database.GetRoomAt(i);
            if (room == null)
                continue;

            int index = i;
            Button button = CreateRoomButton(room, index);
            button.onClick.AddListener(() => SelectRoom(index));
        }
    }

    public void SelectRoomById(string roomId)
    {
        if (database == null || string.IsNullOrEmpty(roomId))
            return;

        for (int i = 0; i < database.RoomCount; i++)
        {
            RoomData room = database.GetRoomAt(i);
            if (room == null || room.id != roomId)
                continue;

            SelectRoom(i);
            return;
        }
    }

    private void SelectRoom(int index)
    {
        if (database == null)
            return;

        selectedIndex = index;
        RoomData room = database.GetRoomAt(index);
        ShowRoom(room);
        RefreshRowColors();
        RoomSelected?.Invoke(room);
    }

    private void ShowRoom(RoomData room)
    {
        if (nameValue == null)
            return;

        if (room == null)
        {
            nameValue.text = "—";
            floorValue.text = "—";
            capacityValue.text = "—";
            typeValue.text = "—";
            currentEventValue.text = "—";
            nextEventValue.text = "—";
            statusValue.text = "Aucune salle";
            statusBadge.color = UnknownColor;
            return;
        }

        nameValue.text = Display(room.name);
        floorValue.text = FormatFloor(room.floor);
        capacityValue.text = FormatCapacity(room.capacity);
        typeValue.text = Display(room.type);
        currentEventValue.text = DisplayEvent(room.currentEvent);
        nextEventValue.text = DisplayEvent(room.nextEvent);
        statusValue.text = FormatStatus(room.availability);
        statusBadge.color = StatusColor(room.availability);
    }

    private void RefreshRowColors()
    {
        for (int i = 0; i < listContent.childCount; i++)
        {
            RoomListRow row = listContent.GetChild(i).GetComponent<RoomListRow>();
            if (row == null)
                continue;

            row.SetSelected(row.Index == selectedIndex);
        }
    }

    private Button CreateRoomButton(RoomData room, int index)
    {
        GameObject row = CreateImage("Room Row", listContent, RowColor);
        SetPreferredHeight(row, 46f);

        Button button = row.AddComponent<Button>();
        button.targetGraphic = row.GetComponent<Image>();
        button.transition = Selectable.Transition.None;

        RoomListRow rowState = row.AddComponent<RoomListRow>();
        rowState.Setup(index, RowColor, SelectedRowColor);

        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(10, 10, 0, 0);
        layout.spacing = 10f;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = true;

        Image bar = CreateImage("Status", row.transform, StatusColor(room.availability)).GetComponent<Image>();
        bar.raycastTarget = false;
        LayoutElement barLayout = bar.gameObject.AddComponent<LayoutElement>();
        barLayout.preferredWidth = 8f;
        barLayout.minWidth = 8f;

        Text name = CreateText("Name", row.transform, Display(room.name), 15, FontStyle.Normal, Color.white, TextAnchor.MiddleLeft);
        LayoutElement nameLayout = name.gameObject.AddComponent<LayoutElement>();
        nameLayout.flexibleWidth = 1f;

        Text status = CreateText("Status", row.transform, FormatStatus(room.availability), 13, FontStyle.Bold, StatusColor(room.availability), TextAnchor.MiddleRight);
        LayoutElement statusLayout = status.gameObject.AddComponent<LayoutElement>();
        statusLayout.preferredWidth = 96f;
        statusLayout.minWidth = 96f;

        return button;
    }

    private Text AddDetailRow(Transform parent, string label)
    {
        GameObject row = new GameObject(label, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        SetPreferredHeight(row, 28f);

        HorizontalLayoutGroup layout = row.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 8f;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = true;

        Text labelText = CreateText("Label", row.transform, label, 14, FontStyle.Normal, LabelColor, TextAnchor.MiddleLeft);
        LayoutElement labelLayout = labelText.gameObject.AddComponent<LayoutElement>();
        labelLayout.preferredWidth = 110f;
        labelLayout.minWidth = 110f;

        Text valueText = CreateText("Value", row.transform, "—", 16, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
        LayoutElement valueLayout = valueText.gameObject.AddComponent<LayoutElement>();
        valueLayout.flexibleWidth = 1f;

        return valueText;
    }

    private GameObject CreateImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.sprite = whiteSprite;
        image.color = color;
        image.type = Image.Type.Simple;
        return go;
    }

    private Text CreateText(string name, Transform parent, string content, int size, FontStyle style, Color color, TextAnchor anchor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text text = go.GetComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.alignment = anchor;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        text.raycastTarget = false;
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetPreferredHeight(GameObject go, float height)
    {
        LayoutElement element = go.GetComponent<LayoutElement>();
        if (element == null)
            element = go.AddComponent<LayoutElement>();

        element.preferredHeight = height;
        element.minHeight = height;
    }

    private static void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null)
            return;

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    private static string Display(string value)
    {
        return string.IsNullOrEmpty(value) ? "Non renseigné" : value;
    }

    private static string DisplayEvent(string value)
    {
        return string.IsNullOrEmpty(value) ? "Aucun" : value;
    }

    private static string FormatFloor(string floor)
    {
        if (string.IsNullOrEmpty(floor))
            return "Non renseigné";

        if (floor == "RDC")
            return "RDC";

        return "Étage " + floor;
    }

    private static string FormatCapacity(int capacity)
    {
        if (capacity <= 1)
            return capacity + " place";

        return capacity + " places";
    }

    private static string FormatStatus(string availability)
    {
        if (availability == "disponible")
            return "Disponible";

        if (availability == "occupé")
            return "Occupé";

        return "Non renseigné";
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
