using UnityEngine;

// Schaltet den Sprung frei.
public class JumpItem : PickupItem
{
    protected override bool OnPickup(GameObject playerObj)
    {
        PlayerAbilities.GetOrCreate().UnlockJump();
        playerObj.GetComponent<Player>().SetCanJump(true);
        return true;
    }
}