using UnityEngine;
using UnityEngine.SceneManagement;

// Tod und Respawn. Mit freigeschaltetem Leben-System kostet jeder Tod ein
// Leben, beim letzten kommt der Game-Over-Screen.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerRespawn : MonoBehaviour
{
    [Header("Spawn")]
    [Tooltip("Leer lassen = Startposition des Players wird benutzt.")]
    [SerializeField] private Transform spawnPoint;

    [Tooltip("Aus = nur teleportieren. An = Szene neu laden (Items kommen zurück, " +
             "Checkpoints gehen verloren).")]
    [SerializeField] private bool reloadSceneOnDeath;

    [Tooltip("Optional: Kamera mitziehen, sonst fliegt sie sichtbar zurück.")]
    [SerializeField] private Transform cameraToSnap;

    [Tooltip("Verhindert, dass eine breite Todeszone mehrere Leben auf einmal kostet.")]
    [SerializeField] private float invulnerableTime = 0.5f;

    private Rigidbody2D rb;
    private Vector3 startPosition;
    private float invulnerableUntil;

    // Nur innerhalb dieser Szene gültig
    private Vector3 checkpointPosition;
    private bool hasCheckpoint;

    public Vector3 RespawnPosition => hasCheckpoint
        ? checkpointPosition
        : (spawnPoint != null ? spawnPoint.position : startPosition);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = spawnPoint != null ? spawnPoint.position : transform.position;
    }

    public void SetCheckpoint(Vector3 position)
    {
        checkpointPosition = position;
        hasCheckpoint = true;
    }

    public void ClearCheckpoint() => hasCheckpoint = false;

    // Wird von DeathZone, DamageZone und Enemy aufgerufen
    public void Die()
    {
        if (Time.time < invulnerableUntil) return;
        invulnerableUntil = Time.time + invulnerableTime;

        var lives = LivesManager.Instance;

        if (lives != null && lives.IsUnlocked && !lives.LoseLife())
        {
            GameOver();
            return;
        }

        if (reloadSceneOnDeath)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        Respawn();
    }

    private void GameOver()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (GameOverUI.Instance != null)
        {
            GameOverUI.Instance.Show();
            return;
        }

        // Ohne GameOverUI in der Szene wenigstens nicht steckenbleiben
        Debug.LogWarning("Kein GameOverUI in der Szene.");
        if (LivesManager.Instance != null) LivesManager.Instance.Refill();
        Respawn();
    }

    public void Respawn()
    {
        Vector3 target = RespawnPosition;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // Beides setzen, sonst zieht die Interpolation sichtbar nach
        transform.position = target;
        rb.position = target;

        if (cameraToSnap != null)
            cameraToSnap.position = new Vector3(target.x, target.y, cameraToSnap.position.z);
    }
}
