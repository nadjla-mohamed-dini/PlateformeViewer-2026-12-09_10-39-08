using System;
using System.Collections;
using UnityEngine;

public class RoomsApiMock : MonoBehaviour, IRoomsDataSource
{
    [SerializeField] private TextAsset roomsJson;

    public IEnumerator GetRooms(
        Action<RoomsFile> onSuccess,
        Action<string> onError
    )
    {
        if (roomsJson == null)
        {
            onError?.Invoke("JSON file is not assigned!");
            yield break;
        }

        RoomsFile data;

        try
        {
            data = JsonUtility.FromJson<RoomsFile>(roomsJson.text);
        }
        catch (Exception exception)
        {
            onError?.Invoke(exception.Message);
            yield break;
        }

        if (data == null || data.rooms == null)
        {
            onError?.Invoke("Could not read rooms from JSON!");
            yield break;
        }

        Debug.Log("Mock API: data received!");

        onSuccess?.Invoke(data);

        yield break;
    }
}
