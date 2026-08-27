using UnityEngine;

// Für Beenden-Buttons. Application.Quit tut im Editor nichts, deshalb wird
// dort stattdessen der Playmode beendet, sonst sucht man ewig nach dem Fehler.
public class QuitGame : MonoBehaviour
{
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
