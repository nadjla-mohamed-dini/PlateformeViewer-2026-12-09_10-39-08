
using System;
using System.Collections;
using UnityEngine;

public interface IRoomsDataSource
{
    IEnumerator GetRooms(
        Action<RoomsFile> onSuccess,
        Action<string> onError
    );
}
