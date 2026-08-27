using UnityEngine;

// Macht alle Gegner animiert, auch die in den nächsten Leveln.
public class EnemyUpgradeItem : PickupItem
{
    [Tooltip("Animator Controller mit Lauf- und Sterbeanimation.")]
    [SerializeField] private RuntimeAnimatorController enemyAnimatorController;

    protected override bool OnPickup(GameObject playerObj)
    {
        if (enemyAnimatorController == null)
        {
            Debug.LogWarning("EnemyUpgradeItem: Kein Animator Controller zugewiesen.");
            return false;
        }

        WorldState.GetOrCreate().SetEnemyAnimatorController(enemyAnimatorController);
        WorldState.ApplyEnemyAnimatorToScene();
        return true;
    }
}
