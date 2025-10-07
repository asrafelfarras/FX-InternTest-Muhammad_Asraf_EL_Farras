using CS.AudioToolkit;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneBGMManager : MonoBehaviour
{
    public static SceneBGMManager Instance;

    [Header("🎵 Music Item Names")]
    public string startSceneMusic = "StartScene";
    public string arSceneMusic = "ARScene";

    [Header("⚙️ Settings")]
    public float fadeDuration = 1f;

    private string currentMusic = "";

    void Awake()
    {
        // Ensure only one manager exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Play music for current scene
        PlaySceneMusic(SceneManager.GetActiveScene().name);
        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.activeSceneChanged -= OnSceneChanged;
    }

    private void OnSceneChanged(Scene oldScene, Scene newScene)
    {
        StartCoroutine(SwitchMusicWithFade(newScene.name));
    }

    private IEnumerator SwitchMusicWithFade(string newSceneName)
    {
        // Fade out current music if playing
        if (!string.IsNullOrEmpty(currentMusic))
        {
            AudioController.Stop(currentMusic, fadeDuration);
            yield return new WaitForSeconds(fadeDuration);
        }

        PlaySceneMusic(newSceneName);
    }

    private void PlaySceneMusic(string sceneName)
    {
        string musicToPlay = "";

        if (sceneName == "StartScene")
            musicToPlay = startSceneMusic;
        else if (sceneName == "ARScene")
            musicToPlay = arSceneMusic;

        if (!string.IsNullOrEmpty(musicToPlay))
        {
            if (currentMusic == musicToPlay) return; // prevent re-playing same track
            currentMusic = musicToPlay;
            AudioController.Play(musicToPlay);
        }
    }
}
