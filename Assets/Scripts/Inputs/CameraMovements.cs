using UnityEngine;

public class CameraMovements : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float zoomSpeed;
    [SerializeField] private float minCamSize;
    [SerializeField] private float maxCamSize;
    [SerializeField] private Vector2 minBounds; // Limite minimale (x, y)
    [SerializeField] private Vector2 maxBounds; // Limite maximale (x, y)

    private Vector3 clickOrigin;

    private void Update()
    {
        // Enregistre position souris lors d'un click droit
        if (Input.GetMouseButtonDown(1))
        {
            clickOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
        }
        // Si click droit enfoncé, déplace la caméra en fonction de la différence de position
        if (Input.GetMouseButton(1))
        {
            Vector3 move = clickOrigin - cam.ScreenToWorldPoint(Input.mousePosition);
            cam.transform.position += move;
            ClampCameraPosition();
        }

        // Zoom in et out avec la molette de la souris
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0.0f)
        {
            Vector3 mouseWorldPosBeforeZoom = cam.ScreenToWorldPoint(Input.mousePosition);

            float dynamicZoomSpeed = zoomSpeed * cam.orthographicSize / maxCamSize;
            float newSize = cam.orthographicSize - scroll * dynamicZoomSpeed;
            cam.orthographicSize = Mathf.Clamp(newSize, minCamSize, maxCamSize);

            Vector3 mouseWorldPosAfterZoom = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector3 zoomOffset = mouseWorldPosBeforeZoom - mouseWorldPosAfterZoom;

            cam.transform.position += zoomOffset;
            ClampCameraPosition();
        }
    }

    private void ClampCameraPosition()
    {
        float camHeight = cam.orthographicSize;
        float camWidth = cam.orthographicSize * cam.aspect;

        float clampedX = Mathf.Clamp(cam.transform.position.x, minBounds.x + camWidth, maxBounds.x - camWidth);
        float clampedY = Mathf.Clamp(cam.transform.position.y, minBounds.y + camHeight, maxBounds.y - camHeight);

        cam.transform.position = new Vector3(clampedX, clampedY, cam.transform.position.z);
    }
}