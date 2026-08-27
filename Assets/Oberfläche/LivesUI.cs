using UnityEngine;
using TMPro;

// Verwendete Dokumentation und Referenzen:
//   CanvasGroup: https://docs.unity3d.com/ScriptReference/CanvasGroup.html
//   TextMeshPro: https://docs.unity3d.com/Manual/com.unity.textmeshpro.html
//   C# event: https://learn.microsoft.com/de-de/dotnet/csharp/language-reference/keywords/event

// Zeigt die Leben an. Versteckt wird über die CanvasGroup und nicht über
// SetActive, ein deaktiviertes Objekt führt kein Update mehr aus und könnte
// sich nach dem Aufsammeln nicht mehr selbst einblenden.
[RequireComponent(typeof(CanvasGroup))]
public class LivesUI : MonoBehaviour
{
    [Tooltip("Ein Eintrag pro Herz, von links nach rechts.")]
    [SerializeField] private GameObject[] heartObjects;

    [Tooltip("Alternative oder Ergänzung zu den Herzen.")]
    [SerializeField] private TextMeshProUGUI livesText;

    private CanvasGroup canvasGroup;
    private LivesManager lives;

    private void Awake() => canvasGroup = GetComponent<CanvasGroup>();

    private void Start()
    {
        Bind();
        Refresh();
    }

    private void OnDestroy()
    {
        if (lives != null) lives.OnChanged -= Refresh;
    }

    // Der Manager entsteht erst beim Aufsammeln des Items
    private void Update()
    {
        if (lives != null || LivesManager.Instance == null) return;

        Bind();
        Refresh();
    }

    private void Bind()
    {
        lives = LivesManager.Instance;
        if (lives != null) lives.OnChanged += Refresh;
    }

    private void Refresh()
    {
        bool show = lives != null && lives.IsUnlocked;

        canvasGroup.alpha = show ? 1f : 0f;
        canvasGroup.blocksRaycasts = show;

        if (!show) return;

        if (heartObjects != null)
        {
            for (int i = 0; i < heartObjects.Length; i++)
            {
                if (heartObjects[i] != null)
                    heartObjects[i].SetActive(i < lives.CurrentLives);
            }
        }

        if (livesText != null) livesText.text = $"{lives.CurrentLives} / {lives.MaxLives}";
    }
}
