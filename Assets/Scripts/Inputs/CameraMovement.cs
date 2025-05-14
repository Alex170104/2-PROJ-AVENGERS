using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float zoomSpeed;
    [SerializeField] private float minCamSize;
    [SerializeField] private float maxCamSize;

    [Header("Map Boundaries")]
    [SerializeField] private float minX;
    [SerializeField] private float maxX;
    [SerializeField] private float minY;
    [SerializeField] private float maxY;

    private Vector3 clickOrigin;
    private float previousCamSize;

    private void Start()
    {
        // Initialiser la taille précédente de la caméra
        previousCamSize = cam.orthographicSize;
    }

    private void Update()
    {
        // Enregistre position souris lors d'un clic droit
        if (Input.GetMouseButtonDown(1))
        {
            clickOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
        }

        // Si clic droit enfoncé, déplace la caméra en fonction de la différence de position
        if (Input.GetMouseButton(1))
        {
            Vector3 move = clickOrigin - cam.ScreenToWorldPoint(Input.mousePosition);
            cam.transform.position += move;

            // Contraindre la position de la caméra aux limites
            cam.transform.position = new Vector3(
                Mathf.Clamp(cam.transform.position.x, minX, maxX),
                Mathf.Clamp(cam.transform.position.y, minY, maxY),
                cam.transform.position.z
            );
        }

        // Zoom in et out avec la molette de la souris
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0.0f)
        {
            float newSize = cam.orthographicSize - scroll * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(newSize, minCamSize, maxCamSize);

            // Ajuster la position verticale en fonction du zoom
            float sizeDifference = cam.orthographicSize - previousCamSize;
            cam.transform.position += new Vector3(0, sizeDifference, 0);

            // Mettre à jour la taille précédente
            previousCamSize = cam.orthographicSize;
        }
    }
}