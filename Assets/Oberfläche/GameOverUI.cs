using UnityEngine;
using UnityEngine.SceneManagement;

// Game-Over-Screen. Gehört in jede Level-Szene, am besten auf denselben
// Canvas wie das Pausemenü (aber als eigenes Panel).
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance { get; private set; }

    // Damit das Pausemenü während des Game Overs nicht dazwischenfunkt
    public static bool IsShowing { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private string levelSelectSceneName = "Levels";

    private void Awake()
    {
        Instance = this;
        IsShowing = false;
    }

    private void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        IsShowing = false;
    }

    public void Show()
    {
        if (panel == null)
        {
            Debug.LogWarning("GameOverUI: Panel nicht gesetzt.");
            return;
        }

        panel.SetActive(true);
        Time.timeScale = 0f;
        IsShowing = true;
    }

    public void BackToLevelSelect() => LeaveTo(levelSelectSceneName);

    public void RetryLevel() => LeaveTo(SceneManager.GetActiveScene().name);

    private void LeaveTo(string sceneName)
    {
        Time.timeScale = 1f;
        IsShowing = false;

        // Erst nach dem Szenenwechsel auffüllen, sonst blitzen die Herzen kurz auf
        if (LivesManager.Instance != null) LivesManager.Instance.RequestRefill();

        SceneManager.LoadScene(sceneName);
    }
}
