using UnityEngine;

// Gibt Skillpunkte für den Skilltree.
public class CoinItem : PickupItem
{
    [SerializeField] private int points = 1;

    protected override bool OnPickup(GameObject playerObj)
    {
        var skills = playerObj.GetComponent<PlayerSkills>();
        if (skills == null)
        {
            Debug.LogWarning($"CoinItem: Keine PlayerSkills auf {playerObj.name}.");
            return false;
        }

        skills.AddSkillPoint(points);
        return true;
    }
}
