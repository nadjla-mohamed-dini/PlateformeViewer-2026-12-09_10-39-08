using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;

    // Vitesse de rotation et de zoom
    public float rotationSpeed = 5f;
    public float zoomSpeed = 10f;

    // Distance min et max
    public float minDistance = 5f;
    public float maxDistance = 50f;

    // Calcule la position de la caméra
    private float distance = 15f;
    private float horizontalAngle = 0f;
    private float verticalAngle = 25f;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("Aucune cible assignée à la caméra !");
            return;
        }

        distance = Vector3.Distance(transform.position, target.position);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Clic droit: tourner autour du bâtiment
        if (Input.GetMouseButton(1))
        {
            // Modifie les angles avec les mouvements de la souris
            horizontalAngle += Input.GetAxis("Mouse X") * rotationSpeed;
            verticalAngle -= Input.GetAxis("Mouse Y") * rotationSpeed;
            verticalAngle = Mathf.Clamp(verticalAngle, 5f, 80f);
        }

        // La molette: rapprocher ou éloigner la caméra
        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;

        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(verticalAngle, horizontalAngle, 0);

        Vector3 position = target.position - rotation * Vector3.forward * distance;

        transform.position = position;
        transform.rotation = rotation;
    }
}
