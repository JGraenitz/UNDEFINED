using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Verwendete Dokumentation und Referenzen:
//   Object.DontDestroyOnLoad: https://docs.unity3d.com/ScriptReference/Object.DontDestroyOnLoad.html
//   Singleton Pattern: https://gameprogrammingpatterns.com/singleton.html
//   C# event: https://learn.microsoft.com/de-de/dotnet/csharp/language-reference/keywords/event
//   Observer Pattern in Unity: https://learn.unity.com/course/design-patterns-unity-6/tutorial/create-modular-and-maintainable-code-with-the-observer-pattern
//   SceneManager.sceneLoaded: https://docs.unity3d.com/ScriptReference/SceneManagement.SceneManager-sceneLoaded.html

// Leben des Spielers, über Szenen hinweg. Solange kein Leben-Item eingesammelt
// wurde, ist das System gesperrt und der Player stirbt ohne Game Over.
public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance { get; private set; }

    [SerializeField] private int maxLives = 3;

    private int currentLives;
    private bool unlocked;
    private bool pendingRefill;

    public event Action OnChanged;

    public bool IsUnlocked => unlocked;
    public int CurrentLives => currentLives;
    public int MaxLives => maxLives;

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

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!pendingRefill) return;

        pendingRefill = false;
        Refill();
    }

    public static LivesManager GetOrCreate()
    {
        if (Instance != null) return Instance;

        Instance = FindFirstObjectByType<LivesManager>();
        if (Instance == null)
            Instance = new GameObject("LivesManager (Auto)").AddComponent<LivesManager>();

        return Instance;
    }

    public void Unlock(int lives)
    {
        maxLives = Mathf.Max(1, lives);
        currentLives = maxLives;
        unlocked = true;
        OnChanged?.Invoke();
    }

    // true = noch am Leben
    public bool LoseLife()
    {
        if (!unlocked) return true;

        currentLives = Mathf.Max(0, currentLives - 1);
        OnChanged?.Invoke();

        return currentLives > 0;
    }

    public void AddLife(int amount = 1)
    {
        if (!unlocked) return;

        currentLives = Mathf.Min(maxLives, currentLives + amount);
        OnChanged?.Invoke();
    }

    // Erst beim nächsten Szenenwechsel auffüllen, sonst blitzen die Herzen
    // beim Game Over kurz auf, bevor die Szene wechselt.
    public void RequestRefill() => pendingRefill = true;

    public void Refill()
    {
        currentLives = maxLives;
        OnChanged?.Invoke();
    }
}
