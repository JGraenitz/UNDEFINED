using UnityEngine;
using UnityEngine.SceneManagement;

// Ziel am Levelende: schaltet das nächste Level frei und geht zur Auswahl zurück.
[RequireComponent(typeof(Collider2D))]
public class LevelGoal : MonoBehaviour
{
    [Tooltip("Nummer DIESES Levels.")]
    [SerializeField] private int currentLevelNumber = 1;

    [Tooltip("Muss in den Build Settings stehen.")]
    [SerializeField] private string levelSelectSceneName = "Levels";

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col == null) gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
        else col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<Player>() == null) return;

        LevelProgressManager.GetOrCreate().UnlockLevel(currentLevelNumber + 1);
        SceneManager.LoadScene(levelSelectSceneName);
    }
}