using UnityEngine;

// Schaltet den Doppelsprung frei.
public class DoubleJumpItem : PickupItem
{
    [Tooltip("Auch den normalen Sprung freischalten - ohne den bringt der Doppelsprung nichts.")]
    [SerializeField] private bool alsoUnlockJump = true;

    protected override bool OnPickup(GameObject playerObj)
    {
        var abilities = PlayerAbilities.GetOrCreate();
        var player = playerObj.GetComponent<Player>();

        abilities.UnlockDoubleJump();
        player.SetCanDoubleJump(true);

        if (alsoUnlockJump)
        {
            abilities.UnlockJump();
            player.SetCanJump(true);
        }

        return true;
    }
}
