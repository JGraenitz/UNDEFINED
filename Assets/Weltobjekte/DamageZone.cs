using UnityEngine;

// Stacheln, Lava und Ähnliches. Kostet ein Leben und setzt zurück.
[RequireComponent(typeof(Collider2D))]
public class DamageZone : MonoBehaviour
{
    [Tooltip("Für einmalige Fallen: verschwindet nach dem Auslösen.")]
    [SerializeField] private bool destroyAfterHit;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col == null) gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
        else col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var respawn = other.GetComponentInParent<PlayerRespawn>();
        if (respawn == null) return;

        respawn.Die();
        if (destroyAfterHit) Destroy(gameObject);
    }
}
