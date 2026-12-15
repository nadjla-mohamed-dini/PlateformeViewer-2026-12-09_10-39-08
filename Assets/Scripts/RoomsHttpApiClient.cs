using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Charge toujours le catalogue Hangar (rooms.json),
/// applique room-live.json, puis tente l'API HTTP pour
/// mettre à jour statut/événements des salles qui matchent.
/// Ne remplace jamais la liste Hangar par un autre bâtiment.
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
        string catalogError;
        RoomsFile catalog = RoomsDataMapper.ParseCatalog(roomsCatalogJson, out catalogError);
        if (catalog == null)
        {
            onError?.Invoke(catalogError);
            yield break;
        }

        string liveError;
        RoomLiveFile live = RoomsDataMapper.ParseLive(roomLiveJson, out liveError);
        if (live != null)
            RoomsDataMapper.MergeCatalogWithLive(catalog, live);
        else
            Debug.LogWarning("Live JSON unavailable: " + liveError);

        if (preferHttp)
        {
            bool httpOk = false;
            string httpError = null;
            ApiRoomsListResponse apiResponse = null;

            yield return FetchRoomsFromHttp(
                data =>
                {
                    httpOk = true;
                    apiResponse = data;
                },
                error => httpError = error
            );

            if (httpOk && apiResponse != null && apiResponse.rooms != null)
            {
                int matched = RoomsDataMapper.MergeCatalogWithApi(catalog, apiResponse);
                Debug.Log(
                    "HTTP API: " + apiResponse.rooms.Length + " rooms received, " +
                    matched + " Hangar rooms updated."
                );
            }
            else
            {
                Debug.LogWarning("HTTP API unavailable, Hangar + room-live only. " + httpError);
            }
        }

        onSuccess?.Invoke(catalog);
    }

    private IEnumerator FetchRoomsFromHttp(
        Action<ApiRoomsListResponse> onSuccess,
        Action<string> onError)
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

            onSuccess?.Invoke(response);
        }
    }
}
