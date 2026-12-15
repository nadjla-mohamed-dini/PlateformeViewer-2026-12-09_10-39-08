using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Client HTTP pour campus-room-status-API.
/// GET /api/v1/rooms — en cas d'échec, repli sur rooms.json + room-live.json.
/// </summary>
public class RoomsHttpApiClient : MonoBehaviour, IRoomsDataSource
{
    [SerializeField] private string baseUrl = "http://localhost:8080/api/v1";
    [SerializeField] private bool preferHttp = true;
    [SerializeField] private float timeoutSeconds = 5f;
    [SerializeField] private TextAsset roomsCatalogJson;
    [SerializeField] private TextAsset roomLiveJson;

    public IEnumerator GetRooms(Action<RoomsFile> onSuccess, Action<string> onError)
    {
        if (preferHttp)
        {
            bool httpOk = false;
            string httpError = null;
            RoomsFile httpData = null;

            yield return FetchRoomsFromHttp(
                data =>
                {
                    httpOk = true;
                    httpData = data;
                },
                error => httpError = error
            );

            if (httpOk && httpData != null && httpData.rooms != null && httpData.rooms.Length > 0)
            {
                Debug.Log("HTTP API: rooms received (" + httpData.rooms.Length + ").");
                onSuccess?.Invoke(httpData);
                yield break;
            }

            Debug.LogWarning("HTTP API unavailable, fallback to live mock. " + httpError);
        }

        yield return LoadFallback(onSuccess, onError);
    }

    private IEnumerator FetchRoomsFromHttp(Action<RoomsFile> onSuccess, Action<string> onError)
    {
        string url = baseUrl.TrimEnd('/') + "/rooms";
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = Mathf.Max(1, Mathf.RoundToInt(timeoutSeconds));
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                onError?.Invoke(request.error);
                yield break;
            }

            string json = request.downloadHandler != null ? request.downloadHandler.text : null;
            if (string.IsNullOrEmpty(json))
            {
                onError?.Invoke("Empty API response.");
                yield break;
            }

            ApiRoomsListResponse response;
            try
            {
                response = JsonUtility.FromJson<ApiRoomsListResponse>(json);
            }
            catch (Exception exception)
            {
                onError?.Invoke("API JSON parse error: " + exception.Message);
                yield break;
            }

            if (response == null || response.rooms == null)
            {
                onError?.Invoke("API response has no rooms.");
                yield break;
            }

            onSuccess?.Invoke(RoomsDataMapper.FromApiResponse(response));
        }
    }

    private IEnumerator LoadFallback(Action<RoomsFile> onSuccess, Action<string> onError)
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
            Debug.LogWarning("Fallback without live file: " + liveError);
            onSuccess?.Invoke(catalog);
            yield break;
        }

        onSuccess?.Invoke(RoomsDataMapper.MergeCatalogWithLive(catalog, live));
        yield break;
    }
}
