using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Mock "live" : catalogue rooms.json + statut/événements room-live.json.
/// </summary>
public class RoomsLiveMock : MonoBehaviour, IRoomsDataSource
{
    [SerializeField] private TextAsset roomsCatalogJson;
    [SerializeField] private TextAsset roomLiveJson;

    public IEnumerator GetRooms(Action<RoomsFile> onSuccess, Action<string> onError)
    {
        string catalogError;
        RoomsFile catalog = RoomsDataMapper.ParseCatalog(roomsCatalogJson, out catalogError);
        if (catalog == null)
        {
            onError?.Invoke(catalogError);
            yield break;
        }

        string liveError;
        RoomLiveFile live = RoomsDataMapper.ParseLive(roomLiveJson, out liveError);
        if (live == null)
        {
            Debug.LogWarning("Live JSON unavailable, catalog only: " + liveError);
            onSuccess?.Invoke(catalog);
            yield break;
        }

        RoomsFile merged = RoomsDataMapper.MergeCatalogWithLive(catalog, live);
        Debug.Log("Live mock: catalog + room-live merged (" + merged.rooms.Length + " rooms).");
        onSuccess?.Invoke(merged);
        yield break;
    }
}
