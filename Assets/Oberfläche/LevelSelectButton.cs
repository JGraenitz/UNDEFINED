using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Schaltet den Button je nach Fortschritt frei.
[RequireComponent(typeof(Button))]
public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private string sceneName = "Level1";
    [SerializeField] private Button button;

    private void Start()
    {
        if (button == null) button = GetComponent<Button>();
        button.interactable = LevelProgressManager.GetOrCreate().IsLevelUnlocked(levelNumber);
    }

    public void LoadLevel() => SceneManager.LoadScene(sceneName);
}