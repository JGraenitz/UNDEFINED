using System;
using System.Collections.Generic;
using UnityEngine;

// Verwendete Dokumentation und Referenzen:
//   ScriptableObject: https://docs.unity3d.com/Manual/class-ScriptableObject.html
//   Object.DontDestroyOnLoad: https://docs.unity3d.com/ScriptReference/Object.DontDestroyOnLoad.html
//   Singleton Pattern: https://gameprogrammingpatterns.com/singleton.html
//   Observer Pattern in Unity: https://learn.unity.com/course/design-patterns-unity-6/tutorial/create-modular-and-maintainable-code-with-the-observer-pattern
//   C# event: https://learn.microsoft.com/de-de/dotnet/csharp/language-reference/keywords/event

// Hält Skillpunkte und freigeschaltete Skills. Lebt über Szenenwechsel hinweg.
public class SkillTreeManager : MonoBehaviour
{
    public static SkillTreeManager Instance { get; private set; }

    [SerializeField] private Skill[] allSkills;

    private readonly Dictionary<string, Skill> skillMap = new Dictionary<string, Skill>();
    private readonly HashSet<string> unlockedSkills = new HashSet<string>();
    private int skillPoints;

    public event Action<Skill> OnSkillUnlocked;

    public Skill[] GetAllSkills() => allSkills ?? new Skill[0];
    public int SkillPoints => skillPoints;
    public bool IsUnlocked(string skillId) => unlockedSkills.Contains(skillId);
    public Skill GetSkill(string skillId) => skillMap.TryGetValue(skillId, out var s) ? s : null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildSkillMap();
    }

    private void BuildSkillMap()
    {
        if (allSkills == null) return;

        foreach (var s in allSkills)
        {
            if (s == null || string.IsNullOrEmpty(s.skillId)) continue;

            if (!skillMap.TryAdd(s.skillId, s))
                Debug.LogWarning($"Doppelte skillId: {s.skillId}");
        }
    }

    public void AddSkillPoint(int amount = 1) => skillPoints += amount;

    // Getrennt von CanUnlock, damit die UI zwischen "zu teuer" und
    // "Voraussetzung fehlt" unterscheiden kann.
    public bool PrerequisitesMet(string skillId)
    {
        var s = GetSkill(skillId);
        if (s?.prerequisites == null) return true;

        foreach (var req in s.prerequisites)
        {
            if (string.IsNullOrEmpty(req)) continue;
            if (!unlockedSkills.Contains(req)) return false;
        }

        return true;
    }

    public bool CanUnlock(string skillId)
    {
        if (!skillMap.TryGetValue(skillId, out var s)) return false;
        if (unlockedSkills.Contains(skillId)) return false;
        if (skillPoints < s.cost) return false;

        return PrerequisitesMet(skillId);
    }

    public bool Unlock(string skillId)
    {
        if (!CanUnlock(skillId)) return false;

        var s = skillMap[skillId];
        skillPoints -= s.cost;
        unlockedSkills.Add(skillId);
        OnSkillUnlocked?.Invoke(s);

        return true;
    }
}