using UnityEngine;

// Ein einzelner Skill im Skilltree. Wird als Asset angelegt und im
// SkillTreeManager eingetragen.
[CreateAssetMenu(fileName = "Skill", menuName = "SkillTree/Skill")]
public class Skill : ScriptableObject
{
    [Header("Meta")]
    public string skillId;              // eindeutig, klein und ohne Leerzeichen
    public string displayName;
    [TextArea] public string description;
    public int cost = 1;

    [Header("Werte")]
    public float addMoveSpeed;
    public float addJumpForce;
    public int addAirJumps;

    [Header("Fähigkeiten")]
    public bool unlockJump;
    public bool unlockDoubleJump;
    public bool unlockWallJump;

    [Tooltip("skillIds, die vorher gekauft sein müssen.")]
    public string[] prerequisites;
}
