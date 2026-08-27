using UnityEngine;

// Verwendete Dokumentation und Referenzen:
//   Rigidbody 2D: https://docs.unity3d.com/Manual/class-Rigidbody2D.html
//   Rigidbody2D.linearVelocity (ersetzt velocity ab Unity 6): https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Rigidbody2D-linearVelocity.html
//   ContactPoint2D.normal: https://docs.unity3d.com/ScriptReference/ContactPoint2D-normal.html
//   Collider2D.isTrigger / OnTriggerEnter2D: https://docs.unity3d.com/ScriptReference/Collider2D-isTrigger.html
//   SpriteRenderer.flipX: https://docs.unity3d.com/ScriptReference/SpriteRenderer-flipX.html
//   Animator.SetTrigger: https://docs.unity3d.com/ScriptReference/Animator.SetTrigger.html
//   LayerMask: https://docs.unity3d.com/ScriptReference/LayerMask.html


// Gegner, der hin- und herläuft. Seitlicher Kontakt kostet den Player ein
// Leben, von oben draufspringen tötet den Gegner.
// Animationen sind optional, ohne Controller läuft alles genauso.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Enemy : MonoBehaviour
{
    [Header("Bewegung")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private bool startMovingRight = true;
    [SerializeField] private bool flipSprite = true;

    [Tooltip("Aus = läuft endlos weiter und dreht nur an Wänden um (BossSpawner).")]
    [SerializeField] private bool usePatrolDistance = true;
    [SerializeField] private float patrolDistance = 3f;

    [Header("Hindernisse (optional)")]
    [Tooltip("Child vorne unten. Ist dort kein Boden, dreht er um.")]
    [SerializeField] private Transform edgeCheck;
    [SerializeField] private float checkRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Draufspringen")]
    [Tooltip("Wie weit über der Gegnermitte der Player sein muss.")]
    [SerializeField] private float stompHeight = 0.3f;
    [SerializeField] private float bounceForce = 8f;

    [Header("Animation")]
    [Tooltip("Leer lassen, wenn der Controller per EnemyUpgradeItem kommt.")]
    [SerializeField] private RuntimeAnimatorController animatorController;
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string dieTrigger = "Die";

    [Tooltip("Sollte zur Länge der Sterbeanimation passen.")]
    [SerializeField] private float deathDuration = 0.5f;

    [Tooltip("Färbung des Platzhalters zurücksetzen, sonst liegt sie über der neuen Grafik.")]
    [SerializeField] private bool resetColorOnUpgrade = true;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Vector3 startPosition;
    private int direction = 1;
    private bool isDead;
    private float lastFlipTime = -99f;

    private bool HasAnimation => animator != null && animator.runtimeAnimatorController != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponent<Animator>();

        startPosition = transform.position;
        direction = startMovingRight ? 1 : -1;
        ApplyFlip();
    }

    private void Start()
    {
        if (animatorController != null) ApplyAnimator(animatorController);

        // Per Item freigeschaltet - gilt auch in späteren Leveln
        if (WorldState.Instance != null)
            ApplyAnimator(WorldState.Instance.EnemyAnimatorController);
    }

    // Wird auch vom EnemyUpgradeItem aufgerufen
    public void ApplyAnimator(RuntimeAnimatorController controller)
    {
        if (controller == null) return;

        if (animator == null) animator = gameObject.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;

        if (resetColorOnUpgrade && spriteRenderer != null)
            spriteRenderer.color = Color.white;
    }

    // Vom BossSpawner benutzt
    public void SetDirection(int dir)
    {
        direction = dir >= 0 ? 1 : -1;
        ApplyFlip();
    }

    public void SetPatrolMode(bool useDistance) => usePatrolDistance = useDistance;

    private void Update()
    {
        if (!HasAnimation) return;
        animator.SetFloat(speedParam, isDead ? 0f : Mathf.Abs(rb.linearVelocity.x));
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        if (ShouldTurn()) Flip();
    }

    private bool ShouldTurn()
    {
        if (usePatrolDistance)
        {
            float offset = transform.position.x - startPosition.x;
            if (direction > 0 && offset >= patrolDistance) return true;
            if (direction < 0 && offset <= -patrolDistance) return true;
        }

        // Kante voraus (nur wenn edgeCheck gesetzt ist)
        if (edgeCheck != null && !Physics2D.OverlapCircle(edgeCheck.position, checkRadius, groundLayer))
            return true;

        return false;
    }

    private void Flip()
    {
        direction *= -1;
        lastFlipTime = Time.time;
        ApplyFlip();

        if (edgeCheck != null)
        {
            Vector3 p = edgeCheck.localPosition;
            p.x = -p.x;
            edgeCheck.localPosition = p;
        }
    }

    // Eine Laufanimation reicht, die Gegenrichtung entsteht durchs Spiegeln
    private void ApplyFlip()
    {
        if (flipSprite && spriteRenderer != null) spriteRenderer.flipX = direction < 0;
    }

    private void OnCollisionEnter2D(Collision2D collision) => HandleContact(collision);
    private void OnCollisionStay2D(Collision2D collision) => HandleContact(collision);

    private void HandleContact(Collision2D collision)
    {
        if (isDead) return;

        CheckWall(collision);

        var respawn = collision.collider.GetComponentInParent<PlayerRespawn>();
        if (respawn == null) return;

        var playerRb = collision.collider.GetComponentInParent<Rigidbody2D>();
        bool fromAbove = collision.transform.position.y > transform.position.y + stompHeight;
        bool falling = playerRb == null || playerRb.linearVelocity.y <= 0.1f;

        if (fromAbove && falling) Stomped(playerRb);
        else respawn.Die();
    }

    // Wanderkennung über die Kollisionsnormalen, gespawnte Gegner brauchen
    // dadurch keine wallCheck-Transforms.
    private void CheckWall(Collision2D collision)
    {
        if ((groundLayer.value & (1 << collision.gameObject.layer)) == 0) return;

        // Kurze Sperre, sonst zappelt er in Ecken hin und her
        if (Time.time - lastFlipTime < 0.2f) return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 n = collision.GetContact(i).normal;
            if (Mathf.Abs(n.x) < 0.7f) continue;   // zu flach, also kein Wandkontakt

            if ((n.x > 0f && direction < 0) || (n.x < 0f && direction > 0))
            {
                Flip();
                return;
            }
        }
    }

    private void Stomped(Rigidbody2D playerRb)
    {
        isDead = true;

        if (playerRb != null)
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;

        if (HasAnimation && !string.IsNullOrEmpty(dieTrigger))
        {
            animator.SetTrigger(dieTrigger);
            Destroy(gameObject, deathDuration);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!usePatrolDistance) return;

        Vector3 basePos = Application.isPlaying ? startPosition : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(basePos + Vector3.left * patrolDistance, basePos + Vector3.right * patrolDistance);
    }
}
