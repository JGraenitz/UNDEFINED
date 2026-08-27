using UnityEngine;

// Verwendete Dokumentation und Referenzen:
//   Observer Pattern in Unity: https://learn.unity.com/course/design-patterns-unity-6/tutorial/create-modular-and-maintainable-code-with-the-observer-pattern
//   C# event: https://learn.microsoft.com/de-de/dotnet/csharp/language-reference/keywords/event
//   Ausfuehrungsreihenfolge: https://docs.unity3d.com/Manual/ExecutionOrder.html


// Verbindet den Player mit dem SkillTreeManager: hört auf neue Käufe und
// wendet beim Szenenstart alles an, was schon gekauft wurde.
[RequireComponent(typeof(Player))]
public class PlayerSkills : MonoBehaviour
{
    private SkillTreeManager manager;
    private Player player;

    public int SkillPoints => manager != null ? manager.SkillPoints : 0;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Start()
    {
        manager = SkillTreeManager.Instance;

        if (manager == null)
        {
            Debug.LogWarning("Kein SkillTreeManager gefunden.");
            return;
        }

        manager.OnSkillUnlocked += Apply;

        // Der Player wird pro Szene neu erzeugt, also alles nochmal anwenden
        foreach (var skill in manager.GetAllSkills())
        {
            if (skill != null && manager.IsUnlocked(skill.skillId))
                Apply(skill);
        }
    }

    private void OnDestroy()
    {
        if (manager != null) manager.OnSkillUnlocked -= Apply;
    }

    public void AddSkillPoint(int amount = 1) => manager?.AddSkillPoint(amount);

    public bool BuySkill(string skillId) => manager != null && manager.Unlock(skillId);

    private void Apply(Skill skill)
    {
        if (player == null || skill == null) return;

        if (skill.addMoveSpeed != 0f) player.AddMoveSpeed(skill.addMoveSpeed);
        if (skill.addJumpForce != 0f) player.AddJumpForce(skill.addJumpForce);
        if (skill.addAirJumps != 0) player.AddAirJumps(skill.addAirJumps);

        // Auch in PlayerAbilities schreiben, weil Player.Initialize() von dort
        // liest und die Reihenfolge der Start()-Aufrufe nicht festgelegt ist.
        var abilities = PlayerAbilities.GetOrCreate();

        if (skill.unlockJump)
        {
            abilities.UnlockJump();
            player.SetCanJump(true);
        }

        if (skill.unlockDoubleJump)
        {
            abilities.UnlockDoubleJump();
            player.SetCanDoubleJump(true);
        }

        if (skill.unlockWallJump)
        {
            abilities.UnlockWallJump();
            player.SetCanWallJump(true);
        }
    }
}