using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

// Skilltree-Panel: baut die Liste aus dem SkillTreeManager und laesst sich
// per Tab oeffnen. Haengt an einem DontDestroyOnLoad-Objekt, damit das UI
// den Szenenwechsel ueberlebt.
public class SkillTreeUI : MonoBehaviour
{
    private static SkillTreeUI instance;

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject skillEntryPrefab;
    [SerializeField] private TextMeshProUGUI pointsText;

    [Header("Input")]
    [SerializeField] private Key openKey = Key.Tab;
    [SerializeField] private bool allowGamepadToggle = true;

    [Header("Erlaubte Szenen")]
    [Tooltip("Nur hier laesst sich der Skilltree oeffnen. Exakte Szenennamen!")]
    [SerializeField] private string[] allowedScenes = { "Level1", "Level2" };

    private readonly List<SkillEntryUI> entries = new List<SkillEntryUI>();
    private SkillTreeManager manager;
    private int lastShownPoints = -1;

    private bool IsAllowedHere
    {
        get
        {
            if (allowedScenes == null || allowedScenes.Length == 0) return true;

            string current = SceneManager.GetActiveScene().name;
            foreach (var s in allowedScenes)
                if (s == current) return true;

            return false;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        manager = SkillTreeManager.Instance;

        if (manager == null) Debug.LogError("SkillTreeUI: Kein SkillTreeManager gefunden.");
        if (panel == null) Debug.LogWarning("SkillTreeUI: Panel nicht gesetzt.");
        if (skillEntryPrefab == null) Debug.LogWarning("SkillTreeUI: Prefab nicht gesetzt.");

        SceneManager.sceneLoaded += OnSceneLoaded;

        BuildUI();
        UpdatePointsText();
        if (panel != null) panel.SetActive(false);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Offenes Panel schliessen, wenn die neue Szene den Skilltree nicht erlaubt
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!IsAllowedHere) ClosePanel();
    }

    private void Update()
    {
        if (panel == null) return;

        if (!IsAllowedHere)
        {
            if (panel.activeSelf) panel.SetActive(false);
            return;
        }

        if (TogglePressed()) TogglePanel();

        // Nur aktualisieren, wenn sich die Punkte wirklich geaendert haben
        // (z.B. Muenze eingesammelt, waehrend das Panel offen ist)
        if (panel.activeSelf && manager != null && manager.SkillPoints != lastShownPoints)
            RefreshAll();
    }

    private bool TogglePressed()
    {
        if (Keyboard.current != null)
        {
            var k = Keyboard.current[openKey];
            if (k != null && k.wasPressedThisFrame) return true;
        }

        if (allowGamepadToggle && Gamepad.current != null)
            return Gamepad.current.buttonNorth.wasPressedThisFrame;

        return false;
    }

    private void BuildUI()
    {
        if (manager == null || skillEntryPrefab == null || contentParent == null) return;

        foreach (Transform child in contentParent) Destroy(child.gameObject);
        entries.Clear();

        foreach (var skill in manager.GetAllSkills())
        {
            if (skill == null) continue;

            var go = Instantiate(skillEntryPrefab, contentParent);
            var entry = go.GetComponent<SkillEntryUI>();

            if (entry == null)
            {
                Debug.LogWarning("skillEntryPrefab hat keine SkillEntryUI-Komponente.");
                continue;
            }

            entry.Initialize(skill, manager, RefreshAll);
            entries.Add(entry);
        }
    }

    private void RefreshAll()
    {
        UpdatePointsText();
        foreach (var e in entries) e.Refresh();
    }

    private void UpdatePointsText()
    {
        if (manager == null || pointsText == null) return;

        lastShownPoints = manager.SkillPoints;
        pointsText.text = $"Skillpunkte: {lastShownPoints}";
    }

    public void TogglePanel()
    {
        if (panel == null || !IsAllowedHere) return;

        bool open = !panel.activeSelf;
        panel.SetActive(open);
        if (open) RefreshAll();
    }

    public void OpenPanel()
    {
        if (panel == null || !IsAllowedHere) return;

        panel.SetActive(true);
        RefreshAll();
    }

    public void ClosePanel()
    {
        if (panel != null) panel.SetActive(false);
    }
}
