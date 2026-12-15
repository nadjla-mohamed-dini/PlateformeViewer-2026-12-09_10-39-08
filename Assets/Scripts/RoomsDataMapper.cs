using System;
using System.Collections.Generic;
using UnityEngine;

public static class RoomsDataMapper
{
    public static string ToLocalAvailability(string apiStatus)
    {
        if (string.IsNullOrEmpty(apiStatus))
            return string.Empty;

        switch (apiStatus.Trim().ToLowerInvariant())
        {
            case "available":
            case "upcoming":
                return "disponible";
            case "occupied":
            case "maintenance":
                return "occupé";
            default:
                return apiStatus;
        }
    }

    public static string FormatEvent(ApiEventDto ev)
    {
        if (ev == null || string.IsNullOrEmpty(ev.title))
            return string.Empty;

        if (!string.IsNullOrEmpty(ev.start))
            return ev.title + " (" + ev.start + ")";

        return ev.title;
    }

    public static RoomsFile FromApiResponse(ApiRoomsListResponse response)
    {
        RoomsFile file = new RoomsFile();
        file.exportDate = response != null ? response.timestamp : DateTime.UtcNow.ToString("o");

        if (response == null || response.rooms == null)
        {
            file.totalRooms = 0;
            file.rooms = new RoomData[0];
            return file;
        }

        List<RoomData> rooms = new List<RoomData>(response.rooms.Length);
        for (int i = 0; i < response.rooms.Length; i++)
        {
            ApiRoomSummaryDto apiRoom = response.rooms[i];
            if (apiRoom == null)
                continue;

            RoomData room = new RoomData();
            room.id = apiRoom.code;
            room.roomCode = apiRoom.code;
            room.name = apiRoom.name;
            room.floor = apiRoom.floor;
            room.capacity = apiRoom.capacity;
            room.type = apiRoom.type;
            room.building = apiRoom.building != null ? apiRoom.building.name : string.Empty;
            room.availability = ToLocalAvailability(apiRoom.status);
            room.currentEvent = FormatEvent(apiRoom.current_event);
            room.nextEvent = FormatEvent(apiRoom.next_event);
            rooms.Add(room);
        }

        file.rooms = rooms.ToArray();
        file.totalRooms = file.rooms.Length;
        return file;
    }

    public static RoomsFile MergeCatalogWithLive(RoomsFile catalog, RoomLiveFile live)
    {
        if (catalog == null)
            return null;

        if (catalog.rooms == null)
            catalog.rooms = new RoomData[0];

        if (live == null || live.rooms == null || live.rooms.Length == 0)
            return catalog;

        int matched = 0;
        for (int i = 0; i < catalog.rooms.Length; i++)
        {
            RoomData room = catalog.rooms[i];
            if (room == null)
                continue;

            RoomLiveEntry match = FindLiveMatch(room, live.rooms);
            if (match == null)
                continue;

            room.roomCode = match.roomCode;
            room.availability = match.isOccupied ? "occupé" : "disponible";
            room.currentEvent = match.currentEvent ?? string.Empty;
            room.nextEvent = match.nextEvent ?? string.Empty;
            matched++;
        }

        Debug.Log("Live merge: " + matched + " Hangar rooms updated.");
        return catalog;
    }

    /// <summary>
    /// Garde le catalogue Hangar et met à jour statut/événements
    /// uniquement pour les salles dont le nom (ou code) correspond à l'API.
    /// </summary>
    public static int MergeCatalogWithApi(RoomsFile catalog, ApiRoomsListResponse api)
    {
        if (catalog == null || catalog.rooms == null || api == null || api.rooms == null)
            return 0;

        int matched = 0;
        for (int i = 0; i < catalog.rooms.Length; i++)
        {
            RoomData room = catalog.rooms[i];
            if (room == null)
                continue;

            ApiRoomSummaryDto apiRoom = FindApiMatch(room, api.rooms);
            if (apiRoom == null)
                continue;

            room.roomCode = apiRoom.code;
            room.availability = ToLocalAvailability(apiRoom.status);
            room.currentEvent = FormatEvent(apiRoom.current_event);
            room.nextEvent = FormatEvent(apiRoom.next_event);
            matched++;
        }

        return matched;
    }

    public static ApiRoomSummaryDto FindApiMatch(RoomData room, ApiRoomSummaryDto[] apiRooms)
    {
        if (room == null || apiRooms == null)
            return null;

        string roomName = room.name ?? string.Empty;
        string roomId = room.id ?? string.Empty;
        string roomCode = room.roomCode ?? string.Empty;

        for (int i = 0; i < apiRooms.Length; i++)
        {
            ApiRoomSummaryDto apiRoom = apiRooms[i];
            if (apiRoom == null)
                continue;

            string apiName = apiRoom.name ?? string.Empty;
            string apiCode = apiRoom.code ?? string.Empty;

            if (!string.IsNullOrEmpty(apiName) &&
                string.Equals(apiName.Trim(), roomName.Trim(), StringComparison.OrdinalIgnoreCase))
                return apiRoom;

            if (!string.IsNullOrEmpty(apiCode) &&
                (string.Equals(apiCode, roomName, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(apiCode, roomId, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(apiCode, roomCode, StringComparison.OrdinalIgnoreCase)))
                return apiRoom;
        }

        return null;
    }

    public static RoomLiveEntry FindLiveMatch(RoomData room, RoomLiveEntry[] liveRooms)
    {
        if (room == null || liveRooms == null)
            return null;

        string name = room.name ?? string.Empty;

        for (int i = 0; i < liveRooms.Length; i++)
        {
            RoomLiveEntry live = liveRooms[i];
            if (live == null || string.IsNullOrEmpty(live.roomCode))
                continue;

            if (MatchesLiveCode(name, live.roomCode))
                return live;
        }

        return null;
    }

    public static bool MatchesLiveCode(string roomName, string roomCode)
    {
        if (string.IsNullOrEmpty(roomName) || string.IsNullOrEmpty(roomCode))
            return false;

        string code = roomCode.Trim().ToUpperInvariant();
        string name = roomName.Trim();

        switch (code)
        {
            case "SALLE_DES_SUCRES":
                return name.IndexOf("SUCRES", StringComparison.OrdinalIgnoreCase) >= 0;
            case "CONTENEUR_BLEU":
                return name.StartsWith("Bleu", StringComparison.OrdinalIgnoreCase);
            case "CONTENEUR_ROUGE":
                return name.StartsWith("Rouge", StringComparison.OrdinalIgnoreCase);
            case "CONTENEUR_VERT":
                return name.StartsWith("Vert", StringComparison.OrdinalIgnoreCase);
            case "CONTENEUR_JAUNE":
                return name.StartsWith("Jaune", StringComparison.OrdinalIgnoreCase);
            default:
                return string.Equals(name, roomCode, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name.Replace(' ', '_'), roomCode, StringComparison.OrdinalIgnoreCase);
        }
    }

    public static RoomsFile ParseCatalog(TextAsset roomsJson, out string error)
    {
        error = null;
        if (roomsJson == null)
        {
            error = "Catalog JSON is not assigned!";
            return null;
        }

        try
        {
            RoomsFile data = JsonUtility.FromJson<RoomsFile>(roomsJson.text);
            if (data == null || data.rooms == null)
            {
                error = "Could not read rooms catalog!";
                return null;
            }

            return data;
        }
        catch (Exception exception)
        {
            error = exception.Message;
            return null;
        }
    }

    public static RoomLiveFile ParseLive(TextAsset liveJson, out string error)
    {
        error = null;
        if (liveJson == null)
        {
            error = "Live JSON is not assigned!";
            return null;
        }

        try
        {
            RoomLiveFile data = JsonUtility.FromJson<RoomLiveFile>(liveJson.text);
            if (data == null || data.rooms == null)
            {
                error = "Could not read live rooms!";
                return null;
            }

            return data;
        }
        catch (Exception exception)
        {
            error = exception.Message;
            return null;
        }
    }
}
