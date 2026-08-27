using UnityEngine;

// Stellt beim Szenenstart wieder her, was im WorldState gespeichert ist.
// Gehört in jede Level-Szene. Hier wird bewusst nicht geblendet, der Fade
// passiert nur einmal beim Aufsammeln.
public class WorldStateApplier : MonoBehaviour
{
    [Tooltip("Aus, wenn dieses Level einen festen Hintergrund hat. " +
             "Der Player wird trotzdem wiederhergestellt.")]
    [SerializeField] private bool applyBackground = true;

    [Tooltip("Leer lassen, wenn das Skript auf dem Hintergrund-Objekt liegt.")]
    [SerializeField] private SpriteRenderer backgroundRenderer;

    [Tooltip("Leer lassen = Camera.main.")]
    [SerializeField] private Camera targetCamera;

    [SerializeField] private string groundCheckName = "GroundCheck";

    private void Start()
    {
        var state = WorldState.Instance;
        if (state == null) return;   // noch nichts verändert

        ApplyBackground(state);
        ApplyPlayer(state);
        ApplyCameraColor(state);
    }

    private void ApplyBackground(WorldState state)
    {
        if (!applyBackground || state.BackgroundSprite == null) return;

        var sr = backgroundRenderer != null ? backgroundRenderer : GetComponent<SpriteRenderer>();
        if (sr == null) return;

        sr.sprite = state.BackgroundSprite;
        SetOpaque(sr);
    }

    private void ApplyPlayer(WorldState state)
    {
        var player = FindFirstObjectByType<Player>();
        if (player == null) return;

        if (state.PlayerSprite != null)
        {
            var sr = player.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = state.PlayerSprite;
                SetOpaque(sr);
            }
        }

        WorldState.ApplyPlayerShape(player.gameObject, groundCheckName);
        WorldState.ApplyPlayerAnimator(player.gameObject);
    }

    private void ApplyCameraColor(WorldState state)
    {
        if (!state.HasCameraColor) return;

        var cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam != null) cam.backgroundColor = state.CameraColor;
    }

    // Falls ein Fade unterbrochen wurde und Alpha auf 0 hängengeblieben ist
    private static void SetOpaque(SpriteRenderer sr)
    {
        Color c = sr.color;
        c.a = 1f;
        sr.color = c;
    }
}