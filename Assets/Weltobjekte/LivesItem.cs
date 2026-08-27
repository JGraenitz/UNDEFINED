using UnityEngine;

// Schaltet das Leben-System frei und blendet die Anzeige ein.
public class LivesItem : PickupItem
{
    [SerializeField] private int lives = 3;

    protected override bool OnPickup(GameObject playerObj)
    {
        LivesManager.GetOrCreate().Unlock(lives);
        return true;
    }
}
