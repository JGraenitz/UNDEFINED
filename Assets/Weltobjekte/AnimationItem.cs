using UnityEngine;

// Schaltet die Player-Animationen frei. Wird im WorldState gemerkt und
// gilt dadurch auch in den folgenden Leveln.
public class AnimationItem : PickupItem
{
    [Tooltip("Animator Controller mit Idle / Run / Jump.")]
    [SerializeField] private RuntimeAnimatorController animatorController;

    protected override bool OnPickup(GameObject playerObj)
    {
        if (animatorController == null)
        {
            Debug.LogWarning("AnimationItem: Kein Animator Controller zugewiesen.");
            return false;
        }

        WorldState.GetOrCreate().SetAnimatorController(animatorController);
        WorldState.ApplyPlayerAnimator(playerObj);
        return true;
    }
}
