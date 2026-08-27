using System.Collections;
using UnityEngine;

// Flagge, die den Respawn-Punkt setzt. Gilt nur innerhalb der Szene,
// beim Verlassen des Levels startet man wieder am Anfang.
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Header("Aussehen")]
    [Tooltip("Sprite im aktivierten Zustand. Leer lassen, wenn der Animator das übernimmt.")]
    [SerializeField] private Sprite activatedSprite;

    [Header("Animation")]
    [Tooltip("Kurzer Größen-Impuls. Braucht keinen Animator.")]
    [SerializeField] private bool punchScale = true;
    [SerializeField] private float punchAmount = 0.25f;
    [SerializeField] private float punchDuration = 0.3f;

    [Tooltip("Trigger im Animator Controller. Der Animator wird automatisch gesucht.")]
    [SerializeField] private string activateTrigger = "Activate";

    [Header("Respawn")]
    [Tooltip("Versatz zur Flagge, damit der Player nicht im Boden steckt.")]
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 0.8f);

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private bool activated;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col == null) gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
        else col.isTrigger = true;
    }

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;

        var respawn = other.GetComponentInParent<PlayerRespawn>();
        if (respawn == null) return;

        activated = true;
        respawn.SetCheckpoint((Vector2)transform.position + spawnOffset);

        if (activatedSprite != null && spriteRenderer != null)
            spriteRenderer.sprite = activatedSprite;

        if (animator != null && animator.runtimeAnimatorController != null
            && !string.IsNullOrEmpty(activateTrigger))
            animator.SetTrigger(activateTrigger);

        if (punchScale) StartCoroutine(Punch());
    }

    // Sinuskurve 0 -> 1 -> 0 ergibt ein weiches Aufploppen
    private IEnumerator Punch()
    {
        Vector3 baseScale = transform.localScale;
        float t = 0f;

        while (t < punchDuration)
        {
            t += Time.deltaTime;
            float s = 1f + Mathf.Sin(Mathf.Clamp01(t / punchDuration) * Mathf.PI) * punchAmount;
            transform.localScale = baseScale * s;
            yield return null;
        }

        transform.localScale = baseScale;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 p = transform.position + (Vector3)spawnOffset;
        Gizmos.DrawWireSphere(p, 0.2f);
        Gizmos.DrawLine(transform.position, p);
    }
}
