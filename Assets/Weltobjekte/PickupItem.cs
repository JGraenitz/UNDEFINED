using UnityEngine;

// Verwendete Dokumentation und Referenzen:
//   Collider2D.isTrigger / OnTriggerEnter2D: https://docs.unity3d.com/ScriptReference/Collider2D-isTrigger.html
//   MonoBehaviour.Reset (nur im Editor): https://docs.unity3d.com/ScriptReference/MonoBehaviour.Reset.html
//   RequireComponent: https://docs.unity3d.com/ScriptReference/RequireComponent.html
//   Script Serialization / SerializeField: https://docs.unity3d.com/Manual/script-Serialization.html
//   Component Pattern: https://gameprogrammingpatterns.com/component.html

// Basis für alle Items, die der Player einsammelt. Kümmert sich um den
// Trigger, das Finden des Players und das Zerstören, die Unterklassen
// implementieren nur noch OnPickup.
[RequireComponent(typeof(Collider2D))]
public abstract class PickupItem : MonoBehaviour
{
    [Tooltip("Optional. Leer lassen = das kollidierende Objekt wird benutzt.")]
    [SerializeField] protected GameObject targetPlayer;

    private bool taken;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col == null) gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
        else col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (taken) return;

        var playerObj = targetPlayer != null ? targetPlayer : other.gameObject;
        if (playerObj.GetComponent<Player>() == null) return;

        // Bei false (z.B. fehlende Referenz) bleibt das Item liegen
        if (!OnPickup(playerObj)) return;

        taken = true;
        Destroy(gameObject);
    }

    // true = eingesammelt, Item verschwindet
    protected abstract bool OnPickup(GameObject playerObj);
}
