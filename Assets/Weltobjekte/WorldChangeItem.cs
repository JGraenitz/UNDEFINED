using System.Collections;
using UnityEngine;

// Verwandelt die Welt beim Aufsammeln: Player-Sprite, Collider, Hintergrund
// und Kamerafarbe. Alles optional, leer lassen, was nicht gebraucht wird.
// Der Zustand landet im WorldState und gilt auch in den nächsten Leveln.
[RequireComponent(typeof(Collider2D))]
public class WorldChangeItem : MonoBehaviour
{
    [Header("Player-Sprite")]
    [SerializeField] private Sprite newPlayerSprite;

    [Tooltip("Kurz halten, sonst sieht man den Player durchsichtig werden.")]
    [SerializeField] private float playerFadeDuration = 0.3f;

    [Header("Player-Collider")]
    [SerializeField] private bool changeCollider;

    [Tooltip("Größe aus dem Sprite berechnen. Achtung: zählt auch transparenten Rand mit.")]
    [SerializeField] private bool autoFitFromSprite = true;
    [SerializeField] private Vector2 newColliderSize = Vector2.one;
    [SerializeField] private Vector2 newColliderOffset = Vector2.zero;

    [Tooltip("Box durch eine Kapsel ersetzen - bleibt seltener an Kanten hängen.")]
    [SerializeField] private bool useCapsuleCollider = true;

    [SerializeField] private bool moveGroundCheck = true;
    [SerializeField] private string groundCheckName = "GroundCheck";

    [Header("Hintergrund")]
    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private Sprite newBackgroundSprite;
    [SerializeField] private float backgroundFadeDuration = 1.5f;

    [Header("Kamerafarbe")]
    [Tooltip("Wirkt nur bei Clear Flags = Solid Color.")]
    [SerializeField] private bool changeCameraColor;
    [SerializeField] private Color newCameraColor = new Color(0.15f, 0.2f, 0.35f);
    [SerializeField] private float cameraFadeDuration = 1.5f;

    [SerializeField] private GameObject targetPlayer;

    private bool triggered;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col == null) gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
        else col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        var playerObj = targetPlayer != null ? targetPlayer : other.gameObject;
        if (playerObj.GetComponent<Player>() == null) return;

        triggered = true;

        SaveState(playerObj);
        HideSelf();
        StartFades(playerObj);
    }

    private void SaveState(GameObject playerObj)
    {
        var state = WorldState.GetOrCreate();

        state.SetPlayerSprite(newPlayerSprite);
        state.SetBackgroundSprite(newBackgroundSprite);
        if (changeCameraColor) state.SetCameraColor(newCameraColor);

        if (!changeCollider) return;

        // bounds.size ist schon in Unity-Einheiten (Pixels Per Unit ist drin)
        Vector2 size = autoFitFromSprite && newPlayerSprite != null
            ? newPlayerSprite.bounds.size
            : newColliderSize;

        state.SetCollider(size, newColliderOffset, useCapsuleCollider);

        if (moveGroundCheck)
            state.SetGroundCheckLocalY(newColliderOffset.y - size.y * 0.5f);

        WorldState.ApplyPlayerShape(playerObj, groundCheckName);
    }

    // Nicht sofort zerstören, sonst brechen die Coroutines mitten im Fade ab
    private void HideSelf()
    {
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
    }

    private void StartFades(GameObject playerObj)
    {
        float longest = 0f;

        if (newPlayerSprite != null)
        {
            var sr = playerObj.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                StartCoroutine(SwapSprite(sr, newPlayerSprite, playerFadeDuration));
                longest = Mathf.Max(longest, playerFadeDuration);
            }
        }

        if (backgroundRenderer != null && newBackgroundSprite != null)
        {
            StartCoroutine(SwapSprite(backgroundRenderer, newBackgroundSprite, backgroundFadeDuration));
            longest = Mathf.Max(longest, backgroundFadeDuration);
        }

        if (changeCameraColor && Camera.main != null)
        {
            StartCoroutine(FadeCameraColor(Camera.main, newCameraColor, cameraFadeDuration));
            longest = Mathf.Max(longest, cameraFadeDuration);
        }

        Destroy(gameObject, longest + 0.1f);
    }

    private IEnumerator SwapSprite(SpriteRenderer sr, Sprite target, float duration)
    {
        float half = Mathf.Max(0.01f, duration * 0.5f);

        yield return FadeAlpha(sr, sr.color.a, 0f, half);
        if (sr == null) yield break;

        sr.sprite = target;
        yield return FadeAlpha(sr, 0f, 1f, half);
    }

    private IEnumerator FadeAlpha(SpriteRenderer sr, float from, float to, float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            if (sr == null) yield break;

            t += Time.deltaTime;
            Color c = sr.color;
            c.a = Mathf.Lerp(from, to, t / duration);
            sr.color = c;

            yield return null;
        }

        if (sr == null) yield break;

        Color end = sr.color;
        end.a = to;
        sr.color = end;
    }

    private IEnumerator FadeCameraColor(Camera cam, Color target, float duration)
    {
        Color start = cam.backgroundColor;
        float t = 0f;

        while (t < duration)
        {
            if (cam == null) yield break;

            t += Time.deltaTime;
            cam.backgroundColor = Color.Lerp(start, target, t / duration);
            yield return null;
        }

        if (cam != null) cam.backgroundColor = target;
    }
}