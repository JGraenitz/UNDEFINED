using UnityEngine;

// Füttert den Animator mit dem Zustand des Players.
// Erwartete Parameter: Speed (Float), IsGrounded (Bool),
// optional VerticalSpeed (Float) für getrennte Sprung-/Fallanimation.
// Ohne zugewiesenen Controller macht das Skript nichts.
[RequireComponent(typeof(Player))]
public class PlayerAnimator : MonoBehaviour
{
    [Header("Parameter-Namen")]
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string groundedParam = "IsGrounded";
    [SerializeField] private string verticalParam = "VerticalSpeed";

    [Header("Optionen")]
    [Tooltip("Eine Laufanimation reicht - die Gegenrichtung entsteht durchs Spiegeln.")]
    [SerializeField] private bool flipWithDirection = true;
    [SerializeField] private float moveThreshold = 0.1f;

    private Animator animator;
    private Rigidbody2D rb;
    private Player player;
    private SpriteRenderer spriteRenderer;
    private bool hasVerticalParam;

    private void Awake()
    {
        player = GetComponent<Player>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        animator = GetComponent<Animator>();
        if (animator == null) animator = gameObject.AddComponent<Animator>();
    }

    private void Start() => CacheParameters();

    // Prüft, welche Parameter der Controller wirklich kennt. Ohne das gibt es
    // Warnungen, wenn VerticalSpeed nicht existiert.
    public void CacheParameters()
    {
        hasVerticalParam = false;
        if (animator == null || animator.runtimeAnimatorController == null) return;

        foreach (var p in animator.parameters)
            if (p.name == verticalParam) hasVerticalParam = true;
    }

    private void Update()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;
        if (rb == null || player == null) return;

        float vx = rb.linearVelocity.x;

        animator.SetFloat(speedParam, Mathf.Abs(vx));
        animator.SetBool(groundedParam, player.IsGrounded);

        if (hasVerticalParam) animator.SetFloat(verticalParam, rb.linearVelocity.y);

        if (flipWithDirection && spriteRenderer != null && Mathf.Abs(vx) > moveThreshold)
            spriteRenderer.flipX = vx < 0f;
    }
}
