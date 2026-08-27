using UnityEngine;

// Parallax: lässt eine Hintergrundebene der Kamera folgen.
// Faktor 1 = folgt exakt (Ebene wirkt unendlich weit weg),
// Faktor 0 = klebt an der Welt. Dazwischen entsteht die Tiefenwirkung.
// Bei mehreren Ebenen: je weiter hinten, desto höher der Faktor.
public class BackgroundFollow : MonoBehaviour
{
    [Tooltip("Leer lassen = Camera.main.")]
    [SerializeField] private Camera targetCamera;

    [Range(0f, 1f)][SerializeField] private float parallaxFactorX = 0.4f;
    [Range(0f, 1f)][SerializeField] private float parallaxFactorY = 0.2f;

    private Camera cam;
    private Vector3 startPosition;
    private Vector3 cameraStart;

    private void Start()
    {
        cam = targetCamera != null ? targetCamera : Camera.main;

        if (cam == null)
        {
            Debug.LogWarning("BackgroundFollow: Keine Kamera gefunden.");
            enabled = false;
            return;
        }

        startPosition = transform.position;
        cameraStart = cam.transform.position;
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        Vector3 delta = cam.transform.position - cameraStart;

        transform.position = new Vector3(
            startPosition.x + delta.x * parallaxFactorX,
            startPosition.y + delta.y * parallaxFactorY,
            startPosition.z);
    }
}
