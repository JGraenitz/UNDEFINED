using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Verwendete Dokumentation und Referenzen:
//   Time.timeScale: https://docs.unity3d.com/ScriptReference/Time-timeScale.html
//   Input System, direkte Geraeteabfrage: https://docs.unity3d.com/Packages/com.unity.inputsystem@1.1/manual/Migration.html
//   SceneManager.LoadScene: https://docs.unity3d.com/ScriptReference/SceneManagement.SceneManager.LoadScene.html
//   Application.Quit (im Editor wirkungslos): https://docs.unity3d.com/ScriptReference/Application.Quit.html

// Pausemenü für Level-Szenen. Gehört in jede Level-Szene und nicht auf ein
// DontDestroyOnLoad-Objekt, sonst könnte man auch im Hauptmenü pausieren.
public class PauseMenu : MonoBehaviour
{
    // Der Player fragt das ab, um im Pausemenü keine Eingaben zu sammeln
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject panel;

    [Tooltip("Muss in den Build Settings stehen.")]
    [SerializeField] private string levelSelectSceneName = "Levels";

    [Header("Input")]
    [SerializeField] private Key pauseKey = Key.Escape;
    [SerializeField] private bool allowGamepadStart = true;

    private void Awake()
    {
        // Falls die vorherige Szene pausiert verlassen wurde
        Time.timeScale = 1f;
        IsPaused = false;
    }

    private void Start()
    {
        if (panel == null)
        {
            Debug.LogWarning("PauseMenu: Panel nicht gesetzt.");
            return;
        }

        panel.SetActive(false);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        IsPaused = false;
    }

    private void Update()
    {
        if (GameOverUI.IsShowing) return;
        if (PausePressed()) TogglePause();
    }

    private bool PausePressed()
    {
        if (Keyboard.current != null)
        {
            var key = Keyboard.current[pauseKey];
            if (key != null && key.wasPressedThisFrame) return true;
        }

        if (allowGamepadStart && Gamepad.current != null)
            return Gamepad.current.startButton.wasPressedThisFrame;

        return false;
    }

    public void TogglePause()
    {
        if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (panel == null) return;

        panel.SetActive(true);
        Time.timeScale = 0f;   // stoppt FixedUpdate und damit die Physik
        IsPaused = true;
    }

    public void Resume()
    {
        if (panel == null) return;

        panel.SetActive(false);
        Time.timeScale = 1f;
        IsPaused = false;
    }

    public void BackToLevelSelect()
    {
        // Erst entfrieren, sonst steht die neue Szene still
        Time.timeScale = 1f;
        IsPaused = false;
        SceneManager.LoadScene(levelSelectSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        IsPaused = false;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
