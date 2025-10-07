using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionAnimator : MonoBehaviour
{
    [Header("Objects that will fade in/out (Canvas)")]
    public Canvas[] fadeCanvases; // You can assign Canvas instead of CanvasGroup
    public GameObject[] activeObjects; // Optional: show/hide regular GameObjects

    [Header("Animation Settings")]
    public float fadeDuration = 1f;
    public float startDelay = 0f;
    public bool fadeInOnStart = true;
    public bool fadeOutOnExit = true;

    private bool hasFadedOut = false;
    private CanvasGroup[] canvasGroups;

    void Awake()
    {
        // Make sure every canvas has a CanvasGroup for fading
        canvasGroups = new CanvasGroup[fadeCanvases.Length];
        for (int i = 0; i < fadeCanvases.Length; i++)
        {
            CanvasGroup cg = fadeCanvases[i].GetComponent<CanvasGroup>();
            if (cg == null)
                cg = fadeCanvases[i].gameObject.AddComponent<CanvasGroup>();

            canvasGroups[i] = cg;
        }
    }

    void Start()
    {
        // Start with fade-in effect
        if (fadeInOnStart)
        {
            foreach (var cg in canvasGroups)
            {
                cg.alpha = 0f;
                LeanTween.alphaCanvas(cg, 1f, fadeDuration)
                    .setDelay(startDelay)
                    .setEaseOutQuad();
            }

            foreach (var go in activeObjects)
            {
                go.SetActive(true);
            }
        }

        // Detect when scene is changing
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    void OnSceneUnloaded(Scene current)
    {
        if (hasFadedOut || !fadeOutOnExit) return;
        hasFadedOut = true;

        foreach (var cg in canvasGroups)
        {
            LeanTween.alphaCanvas(cg, 0f, fadeDuration)
                .setEaseInQuad();
        }

        foreach (var go in activeObjects)
        {
            go.SetActive(false);
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }
}
