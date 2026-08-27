using System.Collections;
using UnityEngine;

// Verwendete Dokumentation und Referenzen:
//   AudioSource: https://docs.unity3d.com/ScriptReference/AudioSource.html
//   Object.DontDestroyOnLoad: https://docs.unity3d.com/ScriptReference/Object.DontDestroyOnLoad.html
//   Singleton Pattern: https://gameprogrammingpatterns.com/singleton.html
//   Coroutines: https://docs.unity3d.com/Manual/Coroutines.html
//   Time.unscaledDeltaTime (laeuft bei timeScale 0 weiter): https://docs.unity3d.com/ScriptReference/Time-unscaledDeltaTime.html

// Hintergrundmusik, die Szenenwechsel überlebt.
[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField] private float fadeDuration = 1f;

    private AudioSource source;
    private AudioClip currentClip;
    private Coroutine fadeRoutine;

    public bool IsPlaying => source != null && source.isPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 0f;
    }

    public static MusicManager GetOrCreate()
    {
        if (Instance != null) return Instance;

        Instance = FindFirstObjectByType<MusicManager>();
        if (Instance == null)
        {
            var go = new GameObject("MusicManager (Auto)");
            go.AddComponent<AudioSource>();
            Instance = go.AddComponent<MusicManager>();
        }

        return Instance;
    }

    // Derselbe Track wird nicht neu gestartet, so kann man dasselbe Item
    // in mehreren Leveln platzieren, ohne dass die Musik springt.
    public void Play(AudioClip clip, float targetVolume = -1f)
    {
        if (clip == null) return;
        if (clip == currentClip && source.isPlaying) return;

        if (targetVolume >= 0f) volume = Mathf.Clamp01(targetVolume);
        currentClip = clip;

        Restart(SwitchTrack(clip));
    }

    public void Stop() => Restart(FadeOutAndStop());

    // Für einen Lautstärke-Slider im Menü
    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        if (source != null && source.isPlaying) source.volume = volume;
    }

    private void Restart(IEnumerator routine)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(routine);
    }

    private IEnumerator SwitchTrack(AudioClip clip)
    {
        if (source.isPlaying) yield return Fade(source.volume, 0f);

        source.clip = clip;
        source.Play();

        yield return Fade(0f, volume);
        fadeRoutine = null;
    }

    private IEnumerator FadeOutAndStop()
    {
        yield return Fade(source.volume, 0f);

        source.Stop();
        currentClip = null;
        fadeRoutine = null;
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;

        while (t < fadeDuration)
        {
            // Unscaled, sonst friert der Fade im Pausemenü ein (timeScale 0)
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }

        source.volume = to;
    }
}
