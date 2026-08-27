using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Verwendete Dokumentation und Referenzen:
//   Object.Instantiate: https://docs.unity3d.com/ScriptReference/Object.Instantiate.html
//   Prefabs: https://docs.unity3d.com/Manual/Prefabs.html
//   Coroutines: https://docs.unity3d.com/Manual/Coroutines.html
//   Animator.SetTrigger: https://docs.unity3d.com/ScriptReference/Animator.SetTrigger.html

// Spawnt in festen Abständen Gegner nach links und rechts und spielt dabei
// eine Animation ab. Die gespawnten Gegner wandern endlos weiter und drehen
// nur an Wänden um, fallen also über Kanten nach unten.
public class BossSpawner : MonoBehaviour
{
    [Header("Gegner")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPointLeft;
    [SerializeField] private Transform spawnPointRight;

    [Header("Timing")]
    [SerializeField] private float initialDelay = 2f;
    [SerializeField] private float spawnInterval = 4f;

    [Tooltip("Wann im Ablauf der Animation der Gegner erscheint.")]
    [SerializeField] private float spawnDelayAfterAnimation = 0.4f;

    [Header("Begrenzung")]
    [Tooltip("0 = unbegrenzt. Bei endlosem Spawnen unbedingt begrenzen.")]
    [SerializeField] private int maxAliveEnemies = 10;

    [Tooltip("Aus = abwechselnd links/rechts.")]
    [SerializeField] private bool spawnBothSides = true;

    [Tooltip("Boss dreht sich zur Spawn-Seite. Nur im abwechselnden Modus sinnvoll.")]
    [SerializeField] private bool faceSpawnDirection;
    [SerializeField] private bool spriteFacesRight = true;

    [Header("Animation")]
    [Tooltip("Leer lassen - wird an den Spawnpunkten gesucht.")]
    [SerializeField] private Animator animatorLeft;
    [SerializeField] private Animator animatorRight;
    [SerializeField] private string spawnTrigger = "Spawn";

    private readonly List<GameObject> spawned = new List<GameObject>();
    private SpriteRenderer rendererLeft;
    private SpriteRenderer rendererRight;
    private bool spawnLeftNext = true;

    private void Awake()
    {
        // Pro Seite einzeln suchen: ein GetComponentInChildren am Parent
        // würde bei zwei Bossen immer nur den ersten finden.
        if (spawnPointLeft != null)
        {
            if (animatorLeft == null) animatorLeft = spawnPointLeft.GetComponentInChildren<Animator>();
            rendererLeft = spawnPointLeft.GetComponentInChildren<SpriteRenderer>();
        }

        if (spawnPointRight != null)
        {
            if (animatorRight == null) animatorRight = spawnPointRight.GetComponentInChildren<Animator>();
            rendererRight = spawnPointRight.GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Start()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("BossSpawner: Kein Gegner-Prefab zugewiesen.");
            enabled = false;
            return;
        }

        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            if (CanSpawn())
            {
                // 0 = beide Seiten
                int direction = spawnBothSides ? 0 : (spawnLeftNext ? -1 : 1);

                FaceDirection(direction);
                PlaySpawnAnimation(direction);

                if (spawnDelayAfterAnimation > 0f)
                    yield return new WaitForSeconds(spawnDelayAfterAnimation);

                Spawn(direction);
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private bool CanSpawn()
    {
        if (maxAliveEnemies <= 0) return true;

        spawned.RemoveAll(e => e == null);
        return spawned.Count < maxAliveEnemies;
    }

    // Spiegeln reicht, eine seitenverkehrte Animation braucht man nicht
    private void FaceDirection(int direction)
    {
        if (!faceSpawnDirection || direction == 0) return;

        var sr = direction < 0 ? rendererLeft : rendererRight;
        if (sr == null) return;

        bool lookingRight = direction > 0;
        sr.flipX = spriteFacesRight ? !lookingRight : lookingRight;
    }

    private void PlaySpawnAnimation(int direction)
    {
        if (direction <= 0) Trigger(animatorLeft);
        if (direction >= 0) Trigger(animatorRight);
    }

    private void Trigger(Animator a)
    {
        if (a == null || a.runtimeAnimatorController == null) return;
        if (string.IsNullOrEmpty(spawnTrigger)) return;

        a.SetTrigger(spawnTrigger);
    }

    private void Spawn(int direction)
    {
        if (direction <= 0) SpawnAt(spawnPointLeft, -1);
        if (direction >= 0) SpawnAt(spawnPointRight, 1);

        if (!spawnBothSides) spawnLeftNext = !spawnLeftNext;
    }

    private void SpawnAt(Transform point, int direction)
    {
        if (point == null) return;

        var go = Instantiate(enemyPrefab, point.position, Quaternion.identity);
        spawned.Add(go);

        var enemy = go.GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogWarning("BossSpawner: Prefab hat keine Enemy-Komponente.");
            return;
        }

        enemy.SetPatrolMode(false);
        enemy.SetDirection(direction);
    }

    public void StopSpawning() => StopAllCoroutines();

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (spawnPointLeft != null) Gizmos.DrawWireSphere(spawnPointLeft.position, 0.3f);
        if (spawnPointRight != null) Gizmos.DrawWireSphere(spawnPointRight.position, 0.3f);
    }
}
