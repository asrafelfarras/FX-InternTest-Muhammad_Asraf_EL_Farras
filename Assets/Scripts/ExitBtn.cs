using UnityEngine;
using UnityEngine.UI;

public class ExitBtn : MonoBehaviour
{
    [Header("Fade Settings")]
    public Image fadeImage;        // Fullscreen black Image
    public float fadeDuration = 1f;
    private bool isQuitting = false;

    public void QuitGame()
    {
        if (isQuitting) return;
        isQuitting = true;

        Debug.Log("Fading out before exit...");

        if (fadeImage != null)
        {
            // Start fully transparent
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;

            // Fade to opaque black
            LeanTween.value(gameObject, 0f, 1f, fadeDuration)
                .setEaseInOutQuad()
                .setOnUpdate((float val) =>
                {
                    Color color = fadeImage.color;
                    color.a = val;
                    fadeImage.color = color;
                })
                .setOnComplete(() =>
                {
                    Debug.Log("Exiting game...");
                    Application.Quit();
                });
        }
        else
        {
            Debug.LogWarning("No fade image assigned, quitting immediately.");
            Application.Quit();
        }
    }
}
