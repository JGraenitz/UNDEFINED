using UnityEngine;

// Verwendete Dokumentation und Referenzen:
//   Object.DontDestroyOnLoad: https://docs.unity3d.com/ScriptReference/Object.DontDestroyOnLoad.html
//   Singleton Pattern: https://gameprogrammingpatterns.com/singleton.html
//   Object.FindFirstObjectByType (ersetzt FindObjectOfType): https://docs.unity3d.com/ScriptReference/Object.FindFirstObjectByType.html

// Merkt sich dauerhafte Fähigkeiten über Szenenwechsel hinweg.
// GetOrCreate legt den Manager notfalls an, sonst gingen die Fähigkeiten
// verloren, wenn man den Playmode direkt in einem Level startet.
public class PlayerAbilities : MonoBehaviour
{
    public static PlayerAbilities Instance { get; private set; }

    [SerializeField] private bool canJump;
    [SerializeField] private bool canDoubleJump;
    [SerializeField] private bool canWallJump;

    public bool CanJump => canJump;
    public bool CanDoubleJump => canDoubleJump;
    public bool CanWallJump => canWallJump;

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

    public static PlayerAbilities GetOrCreate()
    {
        if (Instance != null) return Instance;

        Instance = FindFirstObjectByType<PlayerAbilities>();
        if (Instance == null)
            Instance = new GameObject("PlayerAbilities (Auto)").AddComponent<PlayerAbilities>();

        return Instance;
    }

    public void UnlockJump() => canJump = true;
    public void UnlockDoubleJump() => canDoubleJump = true;
    public void UnlockWallJump() => canWallJump = true;
}
