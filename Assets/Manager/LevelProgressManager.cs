using UnityEngine;

// Merkt sich, welche Level freigeschaltet sind. Lebt über Szenenwechsel hinweg.
public class LevelProgressManager : MonoBehaviour
{
    public static LevelProgressManager Instance { get; private set; }

    [SerializeField] private int highestUnlockedLevel = 1;

    public int HighestUnlockedLevel => highestUnlockedLevel;
    public bool IsLevelUnlocked(int levelNumber) => levelNumber <= highestUnlockedLevel;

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

    // Falls man den Playmode direkt in einem Level startet, existiert das
    // PersistentManagers-Objekt aus dem MainMenu nicht.
    public static LevelProgressManager GetOrCreate()
    {
        if (Instance != null) return Instance;

        Instance = FindFirstObjectByType<LevelProgressManager>();
        if (Instance == null)
            Instance = new GameObject("LevelProgressManager (Auto)").AddComponent<LevelProgressManager>();

        return Instance;
    }

    public void UnlockLevel(int levelNumber)
    {
        if (levelNumber > highestUnlockedLevel) highestUnlockedLevel = levelNumber;
    }
}
