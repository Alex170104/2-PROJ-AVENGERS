using UnityEngine;

public class CameraMovements : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float zoomSpeed = 15.0f;
    [SerializeField] private float minCamSize = 8.0f;
    [SerializeField] private float maxCamSize = 25.0f;
    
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
        }
        
        // Zoom in et out avec la molette de la souris
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0.0f)
        {
            float newSize = cam.orthographicSize - scroll * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(newSize, minCamSize, maxCamSize);
        }
    }
}
