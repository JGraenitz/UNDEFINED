using UnityEngine;

// Startet die Hintergrundmusik. Läuft über den MusicManager weiter,
// auch nach einem Levelwechsel.
public class MusicItem : PickupItem
{
    [SerializeField] private AudioClip musicClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    protected override bool OnPickup(GameObject playerObj)
    {
        if (musicClip == null)
        {
            Debug.LogWarning("MusicItem: Kein AudioClip zugewiesen.");
            return false;
        }

        MusicManager.GetOrCreate().Play(musicClip, volume);
        return true;
    }
}
