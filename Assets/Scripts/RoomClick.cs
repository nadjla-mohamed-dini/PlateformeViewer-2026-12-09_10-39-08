using UnityEngine;

public class RoomClick : MonoBehaviour
{
    // Référence au script qui gère le panel
    public RoomInfoDisplay infoDisplay;

    // Informations de la salle
    public string roomName;
    public string roomType;
    public string roomStatus;
    public string roomEvent;

    // Fonction appelée pour cliquer sur l'objet
    void OnMouseDown()
    {
        Debug.Log("Clic détecté sur : " + roomName);

        if (infoDisplay == null)
        {
            Debug.LogError("InfoDisplay n'est pas assigné sur " + gameObject.name);
            return;
        }

        // Envoie les informations au panel
        infoDisplay.ShowRoomInfo(
            roomName,
            roomType,
            roomStatus,
            roomEvent
        );
    }
}
