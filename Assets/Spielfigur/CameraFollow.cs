using UnityEngine;

// Lässt die Kamera dem Player folgen.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Tooltip("Größer = die Kamera klebt direkter am Ziel.")]
    [SerializeField] private float smoothSpeed = 10f;

    [Tooltip("Ohne Glättung folgen.")]
    [SerializeField] private bool instant;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;

        transform.position = instant
            ? desired
            : Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }
}