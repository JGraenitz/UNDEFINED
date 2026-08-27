using UnityEngine;

// Verwendete Dokumentation und Referenzen:
//   Object.DontDestroyOnLoad: https://docs.unity3d.com/ScriptReference/Object.DontDestroyOnLoad.html
//   Singleton Pattern: https://gameprogrammingpatterns.com/singleton.html
//   Object.FindFirstObjectByType (ersetzt FindObjectOfType): https://docs.unity3d.com/ScriptReference/Object.FindFirstObjectByType.html
//   CapsuleCollider2D: https://docs.unity3d.com/ScriptReference/CapsuleCollider2D.html
//   RuntimeAnimatorController: https://docs.unity3d.com/ScriptReference/RuntimeAnimatorController.html

// Merkt sich Veränderungen an der Welt (Player-Sprite, Collider, Animatoren)
// über Szenenwechsel hinweg. Gilt nur für die laufende Spielsitzung.
public class WorldState : MonoBehaviour
{
    public static WorldState Instance { get; private set; }

    public Sprite PlayerSprite { get; private set; }
    public Sprite BackgroundSprite { get; private set; }

    public Color CameraColor { get; private set; }
    public bool HasCameraColor { get; private set; }

    public Vector2 ColliderSize { get; private set; }
    public Vector2 ColliderOffset { get; private set; }
    public bool HasCollider { get; private set; }
    public bool UseCapsuleCollider { get; private set; }

    public float GroundCheckLocalY { get; private set; }
    public bool HasGroundCheckY { get; private set; }

    public RuntimeAnimatorController AnimatorController { get; private set; }
    public RuntimeAnimatorController EnemyAnimatorController { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static WorldState GetOrCreate()
    {
        if (Instance != null) return Instance;

        Instance = FindFirstObjectByType<WorldState>();
        if (Instance == null)
            Instance = new GameObject("WorldState (Auto)").AddComponent<WorldState>();

        return Instance;
    }

    public void SetPlayerSprite(Sprite sprite) { if (sprite != null) PlayerSprite = sprite; }
    public void SetBackgroundSprite(Sprite sprite) { if (sprite != null) BackgroundSprite = sprite; }
    public void SetAnimatorController(RuntimeAnimatorController c) { if (c != null) AnimatorController = c; }
    public void SetEnemyAnimatorController(RuntimeAnimatorController c) { if (c != null) EnemyAnimatorController = c; }

    public void SetCameraColor(Color color)
    {
        CameraColor = color;
        HasCameraColor = true;
    }

    public void SetCollider(Vector2 size, Vector2 offset, bool useCapsule = false)
    {
        ColliderSize = size;
        ColliderOffset = offset;
        UseCapsuleCollider = useCapsule;
        HasCollider = true;
    }

    public void SetGroundCheckLocalY(float y)
    {
        GroundCheckLocalY = y;
        HasGroundCheckY = true;
    }

    // Für die aktuelle Szene. Beim Szenenwechsel nicht nötig, da sich Enemy
    // den Controller in Start() selbst holt.
    public static void ApplyEnemyAnimatorToScene()
    {
        if (Instance == null || Instance.EnemyAnimatorController == null) return;

        foreach (var e in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            e.ApplyAnimator(Instance.EnemyAnimatorController);
    }

    public static void ApplyPlayerAnimator(GameObject playerObj)
    {
        if (playerObj == null || Instance == null || Instance.AnimatorController == null) return;

        var animator = playerObj.GetComponent<Animator>();
        if (animator == null) animator = playerObj.AddComponent<Animator>();

        animator.runtimeAnimatorController = Instance.AnimatorController;
        animator.applyRootMotion = false;

        var pa = playerObj.GetComponent<PlayerAnimator>();
        if (pa == null) pa = playerObj.AddComponent<PlayerAnimator>();

        pa.enabled = true;
        pa.CacheParameters();
    }

    // Wird beim Aufsammeln und beim Szenenstart benutzt, damit es nur eine
    // Implementierung gibt.
    public static void ApplyPlayerShape(GameObject playerObj, string groundCheckName = "GroundCheck")
    {
        if (playerObj == null || Instance == null) return;

        if (Instance.HasCollider)
        {
            if (Instance.UseCapsuleCollider) ApplyCapsule(playerObj);
            else ApplyExistingCollider(playerObj);
        }

        if (!Instance.HasGroundCheckY) return;

        var gc = playerObj.transform.Find(groundCheckName);
        if (gc == null)
        {
            Debug.LogWarning($"WorldState: Kein Child '{groundCheckName}' am Player.");
            return;
        }

        Vector3 p = gc.localPosition;
        p.y = Instance.GroundCheckLocalY;
        gc.localPosition = p;
    }

    // Kapsel statt Box: verhakt sich seltener an Kanten und Schrägen
    private static void ApplyCapsule(GameObject playerObj)
    {
        var box = playerObj.GetComponent<BoxCollider2D>();
        var capsule = playerObj.GetComponent<CapsuleCollider2D>();

        if (capsule == null)
        {
            capsule = playerObj.AddComponent<CapsuleCollider2D>();

            // Physics Material übernehmen, sonst ist die Friction-0-Einstellung weg
            if (box != null) capsule.sharedMaterial = box.sharedMaterial;
        }

        capsule.direction = CapsuleDirection2D.Vertical;
        capsule.size = Instance.ColliderSize;
        capsule.offset = Instance.ColliderOffset;

        if (box != null) Destroy(box);
    }

    private static void ApplyExistingCollider(GameObject playerObj)
    {
        var box = playerObj.GetComponent<BoxCollider2D>();
        if (box != null)
        {
            box.size = Instance.ColliderSize;
            box.offset = Instance.ColliderOffset;
            return;
        }

        var capsule = playerObj.GetComponent<CapsuleCollider2D>();
        if (capsule != null)
        {
            capsule.size = Instance.ColliderSize;
            capsule.offset = Instance.ColliderOffset;
            return;
        }

        Debug.LogWarning("WorldState: Kein Collider2D am Player gefunden.");
    }
}
