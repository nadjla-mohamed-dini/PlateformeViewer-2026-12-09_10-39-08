using UnityEngine;
using TMPro;

public class RoomInfoDisplay : MonoBehaviour
{
    // Référence vers le panel
    public GameObject infoPanel;

    // Références vers textes dans le panel
    public TMP_Text roomNameText;
    public TMP_Text roomTypeText;
    public TMP_Text roomStatusText;
    public TMP_Text roomEventText;

    void Start()
    {
        if (infoPanel == null)
        {
            Debug.LogError("InfoPanel n'est pas assigné dans UIManager.");
            return;
        }

        infoPanel.SetActive(false);
        Debug.Log("RoomInfoDisplay est démarré. InfoPanel masqué.");
    }

    // Affiche les informations de la salle sélectionnée
    public void ShowRoomInfo(
        string roomName,
        string roomType,
        string roomStatus,
        string roomEvent)
    {
        if (infoPanel == null || roomNameText == null ||
            roomTypeText == null || roomStatusText == null ||
            roomEventText == null)
        {
            Debug.LogError("Une référence de l'interface est manquante.");
            return;
        }

        // Met à jour le nom, le type, le statut et l'événement (A tester avec API)
        roomNameText.text = roomName;
        roomTypeText.text = "Type : " + roomType;
        roomStatusText.text = "Statut : " + roomStatus;
        roomEventText.text = "Événement : " + roomEvent;

        // Rend le panneau visible
        infoPanel.SetActive(true);
    }

    // Cache le panneau d'informations
    public void HideRoomInfo()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }
}
