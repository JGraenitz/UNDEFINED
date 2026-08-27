using UnityEngine;

// Unsichtbare Zone unter dem Level. Wer hier reinfällt, stirbt.
// Sehr breit und dick machen, damit man nicht durchtunneln kann.
[RequireComponent(typeof(Collider2D))]
public class DeathZone : MonoBehaviour
{
    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col == null) gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
        else col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // InParent, falls der Collider auf einem Child des Players liegt
        var respawn = other.GetComponentInParent<PlayerRespawn>();
        if (respawn != null) respawn.Die();
    }
}
