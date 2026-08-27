using UnityEngine;
using UnityEngine.InputSystem;

// Verwendete Dokumentation und Referenzen:
//   Ausfuehrungsreihenfolge: https://docs.unity3d.com/Manual/ExecutionOrder.html
//   Rigidbody 2D: https://docs.unity3d.com/Manual/class-Rigidbody2D.html
//   Rigidbody2D.linearVelocity (ersetzt velocity ab Unity 6): https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Rigidbody2D-linearVelocity.html
//   Physics2D.OverlapCircle: https://docs.unity3d.com/ScriptReference/Physics2D.OverlapCircle.html
//   Bodencheck per OverlapCircle (verbreitetes Verfahren): https://www.codemahal.com/making-the-player-jump-1
//   ContactPoint2D.normal: https://docs.unity3d.com/ScriptReference/ContactPoint2D-normal.html
//   Rigidbody2D.sleepMode: https://docs.unity3d.com/ScriptReference/Rigidbody2D-sleepMode.html
//   Physics Material 2D: https://docs.unity3d.com/Manual/class-PhysicsMaterial2D.html
//   Input System, direkte Geraeteabfrage: https://docs.unity3d.com/Packages/com.unity.inputsystem@1.1/manual/Migration.html
//   2D Character Controller als Referenz fuer Aufbau und Werte: https://github.com/Brackeys/2D-Character-Controller
//   Script Serialization / SerializeField: https://docs.unity3d.com/Manual/script-Serialization.html
//   OnDrawGizmosSelected: https://docs.unity3d.com/ScriptReference/MonoBehaviour.OnDrawGizmosSelected.html

// Steuerung für den 2D-Player: Laufen, Sprung, Luftsprünge, Wandsprung und Schrägen.
//
// Schrägen und Wände werden über die echten Kollisionsnormalen erkannt, nicht
// über Raycasts. Auf einer Tilemap ist das deutlich zuverlässiger: Ein Raycast,
// der innerhalb des Composite Colliders startet, trifft je nach Projekt-
// einstellung mal und mal nicht.
[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [Header("Bewegung")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Luftsprünge")]
    [Tooltip("Zusätzliche Sprünge in der Luft. 1 = Doppelsprung.")]
    [SerializeField] private int maxAirJumps = 1;

    [Tooltip("An = von einer Kante fallen verbraucht schon einen Luftsprung.")]
    [SerializeField] private bool countFallAsJump = true;

    [Tooltip("Wie lange nach dem letzten Bodenkontakt noch normal gesprungen " +
             "werden darf. Fängt kurzes Flackern von isGrounded ab.")]
    [SerializeField] private float coyoteTime = 0.12f;

    [Header("Wandsprung")]
    [Tooltip("Wird per Skill freigeschaltet.")]
    [SerializeField] private bool canWallJump;

    [Tooltip("X = weg von der Wand, Y = nach oben.")]
    [SerializeField] private Vector2 wallJumpForce = new Vector2(6f, 8f);

    [Tooltip("Ohne diese Sperre zieht man sofort wieder zur Wand.")]
    [SerializeField] private float wallJumpControlLock = 0.15f;

    [SerializeField] private bool wallSlide = true;
    [SerializeField] private float wallSlideSpeed = 2f;
    [SerializeField] private bool wallJumpResetsAirJumps = true;

    [Header("Schrägen")]
    [Tooltip("Steiler als das gilt als Wand.")]
    [SerializeField] private float maxSlopeAngle = 50f;

    [Tooltip("Bergauf genauso schnell vorankommen wie auf flachem Boden.")]
    [SerializeField] private bool keepSpeedOnSlopes = true;

    [Tooltip("Wie lange nach einem Sprung das Festhalten auf Schrägen gesperrt ist.")]
    [SerializeField] private float jumpFreezeBlockTime = 0.2f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [Header("Fähigkeiten")]
    [SerializeField] private bool canJump;
    [SerializeField] private bool canDoubleJump;

    [Header("Debug")]
    [SerializeField] private bool showDebugOverlay;

    private Rigidbody2D rb;
    private float baseGravityScale;

    private float horizontalInput;
    private bool jumpRequested;
    private bool isGrounded;
    private bool wasGrounded;
    private int airJumpsUsed;
    private bool leftGroundByJumping;
    private float lastGroundedTime = -99f;

    // Kommt aus den Kollisionskontakten
    private bool hasGroundContact;
    private bool hasWallContact;
    private Vector2 slopeNormal = Vector2.up;
    private Vector2 wallNormal = Vector2.right;
    private float slopeAngle;
    private bool onSlope;

    private bool wasMovingOnSlope;
    private bool frozenOnSlope;
    private float freezeBlockedUntil = -99f;
    private float controlLockedUntil = -99f;

    private bool CanGroundJump => Time.time - lastGroundedTime <= coyoteTime;

    #region Public API

    public void SetCanJump(bool value) => canJump = value;
    public void SetCanDoubleJump(bool value) => canDoubleJump = value;
    public void SetCanWallJump(bool value) => canWallJump = value;

    public bool CanJump => canJump;
    public bool CanDoubleJump => canDoubleJump;
    public bool CanWallJump => canWallJump;

    public bool IsGrounded => isGrounded;
    public bool OnSlope => onSlope;
    public bool OnWall => hasWallContact && !isGrounded;
    public float HorizontalInput => horizontalInput;

    public void AddMoveSpeed(float amount) => moveSpeed += amount;
    public void AddJumpForce(float amount) => jumpForce += amount;
    public void AddAirJumps(int amount) => maxAirJumps += amount;

    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        baseGravityScale = rb.gravityScale;

        // Wichtig: Ein schlafender Rigidbody feuert keine Collision-Callbacks
        // mehr. Beim Festhalten auf einer Schräge würde er einschlafen, der
        // Bodenkontakt verschwindet und der Sprung gilt als Luftsprung.
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
    }

    private void Start()
    {
        if (groundCheck == null)
            Debug.LogWarning("Player: groundCheck nicht zugewiesen.");

        var abilities = PlayerAbilities.GetOrCreate();
        canJump = abilities.CanJump;
        canDoubleJump = abilities.CanDoubleJump;
        canWallJump = abilities.CanWallJump;
    }

    private void Update()
    {
        if (PauseMenu.IsPaused) return;

        horizontalInput = ReadHorizontal();
        if (ReadJumpPressed()) jumpRequested = true;
    }

    private void FixedUpdate()
    {
        UpdateGroundedState();
        ApplyMovement();
        ProcessJump();

        // Die Collision-Callbacks laufen nach FixedUpdate und füllen das neu
        hasGroundContact = false;
        hasWallContact = false;
        onSlope = false;
        slopeNormal = Vector2.up;
        slopeAngle = 0f;
    }

    #region Kollisionskontakte

    private void OnCollisionEnter2D(Collision2D collision) => EvaluateContacts(collision);
    private void OnCollisionStay2D(Collision2D collision) => EvaluateContacts(collision);

    // Nimmt von allen Kontaktnormalen die, die am stärksten nach oben zeigt,
    // das ist die Bodenneigung. Seitliche Normalen sind Wände.
    private void EvaluateContacts(Collision2D collision)
    {
        if ((groundLayer.value & (1 << collision.gameObject.layer)) == 0) return;

        float bestAngle = 999f;
        Vector2 bestNormal = Vector2.up;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 n = collision.GetContact(i).normal;
            float angle = Vector2.Angle(n, Vector2.up);

            if (angle < bestAngle)
            {
                bestAngle = angle;
                bestNormal = n;
            }

            if (angle > maxSlopeAngle && angle < 135f && Mathf.Abs(n.x) > 0.5f)
            {
                hasWallContact = true;
                wallNormal = n;
            }
        }

        if (bestAngle > maxSlopeAngle) return;   // nur Wände berührt

        hasGroundContact = true;
        slopeNormal = bestNormal;
        slopeAngle = bestAngle;
        onSlope = bestAngle > 0.5f;
    }

    #endregion

    #region Input

    private float ReadHorizontal()
    {
        if (Gamepad.current != null)
        {
            float gs = Gamepad.current.leftStick.ReadValue().x;
            if (Mathf.Abs(gs) > 0.01f) return Mathf.Sign(gs);
        }

        if (Keyboard.current != null)
        {
            bool left = Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed;
            bool right = Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed;

            if (left && !right) return -1f;
            if (right && !left) return 1f;
        }

        return 0f;
    }

    private bool ReadJumpPressed()
    {
        if (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame) return true;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) return true;
        return false;
    }

    #endregion

    #region Bewegung

    private void UpdateGroundedState()
    {
        bool grounded = groundCheck != null
            && Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Echter Kontakt zählt auch, auf steilen Schrägen liegt der
        // GroundCheck-Kreis schon mal daneben.
        grounded = grounded || hasGroundContact;

        if (grounded)
        {
            airJumpsUsed = 0;
            lastGroundedTime = Time.time;
        }
        else if (wasGrounded)
        {
            if (!leftGroundByJumping && countFallAsJump) airJumpsUsed = 1;
            leftGroundByJumping = false;
        }

        wasGrounded = grounded;
        isGrounded = grounded;
    }

    private void ApplyMovement()
    {
        bool hasInput = Mathf.Abs(horizontalInput) > 0.01f;

        UpdateSlopeFreeze(hasInput);

        if (frozenOnSlope)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
            wasMovingOnSlope = false;
            return;
        }

        rb.gravityScale = baseGravityScale;

        // Während der Sprungsperre nicht projizieren, sonst wird die frische
        // Sprunggeschwindigkeit wieder auf Laufgeschwindigkeit gezogen.
        bool jumping = Time.time < freezeBlockedUntil;

        if (hasGroundContact && onSlope && hasInput && !jumping)
        {
            MoveAlongSlope();
            return;
        }

        wasMovingOnSlope = false;

        // Nach einem Wandsprung kurz keine Steuerung, sonst klebt man sofort
        // wieder an der Wand.
        if (Time.time < controlLockedUntil) return;

        Vector2 vel = rb.linearVelocity;
        vel.x = horizontalInput * moveSpeed;

        if (wallSlide && canWallJump && OnWall && vel.y < -wallSlideSpeed)
            vel.y = -wallSlideSpeed;

        rb.linearVelocity = vel;
    }

    private void MoveAlongSlope()
    {
        Vector2 tangent = new Vector2(slopeNormal.y, -slopeNormal.x);
        float speed = moveSpeed;

        // Ohne Ausgleich wäre die horizontale Komponente nur moveSpeed * cos(Winkel)
        if (keepSpeedOnSlopes)
        {
            float cos = Mathf.Cos(slopeAngle * Mathf.Deg2Rad);
            if (cos > 0.1f) speed = moveSpeed / cos;
        }

        rb.linearVelocity = tangent * (horizontalInput * speed);
        wasMovingOnSlope = true;
    }

    // Ohne Reibung (Physics Material mit Friction 0) rutscht der Player sonst
    // jede Schräge hinunter, sobald man die Taste loslässt.
    private void UpdateSlopeFreeze(bool hasInput)
    {
        if (Time.time < freezeBlockedUntil || hasInput || jumpRequested
            || !hasGroundContact || !onSlope)
        {
            frozenOnSlope = false;
            return;
        }

        frozenOnSlope = true;
    }

    #endregion

    #region Sprung

    private void ProcessJump()
    {
        if (jumpRequested && canJump)
        {
            if (CanGroundJump)
            {
                lastGroundedTime = -99f;   // Coyote Time verbrauchen
                leftGroundByJumping = true;
                Jump(new Vector2(rb.linearVelocity.x, jumpForce));
            }
            else if (canWallJump && OnWall)
            {
                WallJump();
            }
            else if (canDoubleJump && airJumpsUsed < maxAirJumps)
            {
                airJumpsUsed++;
                Jump(new Vector2(rb.linearVelocity.x, jumpForce));
            }
        }

        jumpRequested = false;
    }

    private void WallJump()
    {
        controlLockedUntil = Time.time + wallJumpControlLock;
        if (wallJumpResetsAirJumps) airJumpsUsed = 0;

        // Richtung aus der Wandnormalen, zeigt immer von der Wand weg
        float dirX = Mathf.Sign(wallNormal.x);
        Jump(new Vector2(dirX * wallJumpForce.x, wallJumpForce.y));
    }

    private void Jump(Vector2 velocity)
    {
        rb.gravityScale = baseGravityScale;
        frozenOnSlope = false;
        freezeBlockedUntil = Time.time + jumpFreezeBlockTime;

        rb.linearVelocity = velocity;
    }

    #endregion

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    private void OnGUI()
    {
        if (!showDebugOverlay) return;

        GUI.Label(new Rect(10, 10, 420, 20), $"grounded: {isGrounded} / Kontakt: {hasGroundContact}");
        GUI.Label(new Rect(10, 30, 420, 20), $"Luftsprünge: {airJumpsUsed} / {maxAirJumps}");
        GUI.Label(new Rect(10, 50, 420, 20), $"Schräge: {onSlope} ({slopeAngle:F1}°) / fixiert: {frozenOnSlope}");
        GUI.Label(new Rect(10, 70, 420, 20), $"Wand: {OnWall}");
    }
}