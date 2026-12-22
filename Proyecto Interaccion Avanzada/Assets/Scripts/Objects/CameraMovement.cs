using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraMovement : MonoBehaviour
{
    public Tilemap tilemap;
    public float padding = 0.5f;

    public void FitCameraToMaze()
    {
        if (tilemap == null)
            return;

        Camera cam = GetComponent<Camera>();

        if (cam == null)
            return;

        // Obtener los limites reales de las celdas ocupadas
        tilemap.CompressBounds();

        BoundsInt bounds = tilemap.cellBounds;

        Vector3 min = tilemap.CellToWorld(bounds.min);
        Vector3 max = tilemap.CellToWorld(bounds.max);

        float width = Mathf.Abs(max.x - min.x);
        float height = Mathf.Abs(max.y - min.y);

        // Centro del laberinto
        Vector3 center = (min + max) / 2f;

        transform.position = new Vector3(
            center.x,
            center.y,
            transform.position.z
        );

        // Mostrar todo el laberinto, considerando la pantalla
        cam.orthographic = true;

        float sizeY = height / 2f;
        float sizeX = width / (2f * cam.aspect);

        cam.orthographicSize = Mathf.Max(sizeY, sizeX) + padding;
    }
}
