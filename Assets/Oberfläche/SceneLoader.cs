using UnityEngine;
using UnityEngine.SceneManagement;

// Für Buttons, die eine Szene laden. Im OnClick unter "Static Parameters"
// auswählen, sonst gibt es kein Textfeld für den Szenennamen.
public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);
}