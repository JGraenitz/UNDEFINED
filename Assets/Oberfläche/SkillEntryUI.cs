using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Ein Eintrag in der Skill-Liste. Redet direkt mit dem SkillTreeManager,
// nicht mit PlayerSkills - das Player-Objekt wird pro Szene neu erzeugt.
public class SkillEntryUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Button unlockButton;
    [SerializeField] private TextMeshProUGUI unlockButtonText;

    private SkillTreeManager manager;
    private Skill skill;

    public void Initialize(Skill skill, SkillTreeManager manager, System.Action onStateChanged)
    {
        if (skill == null) return;

        this.skill = skill;
        this.manager = manager;

        if (nameText != null) nameText.text = skill.displayName;
        if (descriptionText != null) descriptionText.text = skill.description;
        if (costText != null) costText.text = $"Kosten: {skill.cost}";

        if (unlockButton != null)
        {
            unlockButton.onClick.RemoveAllListeners();
            unlockButton.onClick.AddListener(() =>
            {
                if (manager == null || !manager.Unlock(skill.skillId)) return;
                onStateChanged?.Invoke();
            });
        }
        else
        {
            Debug.LogWarning($"{name}: unlockButton nicht zugewiesen.");
        }

        Refresh();
    }

    public void Refresh()
    {
        if (skill == null || manager == null) return;

        bool unlocked = manager.IsUnlocked(skill.skillId);
        bool can = manager.CanUnlock(skill.skillId);

        if (unlockButton != null) unlockButton.interactable = can;
        if (unlockButtonText == null) return;

        if (unlocked) unlockButtonText.text = "Freigeschaltet";
        else if (can) unlockButtonText.text = "Kaufen";
        else if (!manager.PrerequisitesMet(skill.skillId)) unlockButtonText.text = "Voraussetzung fehlt";
        else unlockButtonText.text = "Nicht genug Punkte";
    }
}
