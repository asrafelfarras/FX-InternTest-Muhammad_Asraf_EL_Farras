using CS.AudioToolkit;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HelicopterReset : MonoBehaviour
{
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    private bool isTriviaVisible = false;
    private GameObject triviaInstance;

    [Header("References")]
    public GameObject triviaPrefab;
    public Camera mainCamera;
    public AudioSource heliAudio; // optional looping audio

    [Header("Trivia Fade Settings")]
    public float fadeDuration = 0.5f;

    private float initialDistance = 0f;

    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalScale = transform.localScale;

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Update()
    {
        HandleTouchControls();

        if (triviaInstance != null)
            triviaInstance.transform.LookAt(mainCamera.transform);
    }

    void HandleTouchControls()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButton(0))
        {
            float rotationSpeed = 50f;
            float horizontal = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            transform.Rotate(Vector3.up, -horizontal, Space.World);
        }
#else
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                float rotationSpeed = 0.2f;
                transform.Rotate(Vector3.up, -t.deltaPosition.x * rotationSpeed, Space.World);
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
                initialDistance = Vector2.Distance(t0.position, t1.position);
            else
            {
                float currentDist = Vector2.Distance(t0.position, t1.position);
                if (Mathf.Approximately(initialDistance, 0)) return;
                float scaleFactor = currentDist / initialDistance;
                Vector3 newScale = originalScale * scaleFactor;
                float minScale = 0.05f, maxScale = 5f;
                newScale = Vector3.Max(newScale, Vector3.one * minScale);
                newScale = Vector3.Min(newScale, Vector3.one * maxScale);
                transform.localScale = newScale;
            }
        }
#endif
    }

    private void OnMouseDown()
    {
        ToggleTrivia();
    }

    private void ToggleTrivia()
    {
        if (triviaInstance == null)
        {
            triviaInstance = Instantiate(triviaPrefab, transform.position + Vector3.up * 2f, Quaternion.identity);
            triviaInstance.transform.LookAt(mainCamera.transform);
            CanvasGroup cg = triviaInstance.GetComponent<CanvasGroup>();
            if (cg != null) StartCoroutine(FadeCanvasGroup(cg, 0, 1, fadeDuration));

            if (heliAudio != null && !heliAudio.isPlaying)
            {
                heliAudio.loop = true;
                heliAudio.Play();
            }
            isTriviaVisible = true;
        }
        else
        {
            CanvasGroup cg = triviaInstance.GetComponent<CanvasGroup>();
            if (cg != null) StartCoroutine(FadeOutAndDestroy(cg, fadeDuration));

            if (heliAudio != null)
                heliAudio.Stop();

            triviaInstance = null;
            isTriviaVisible = false;
        }
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float start, float end, float duration)
    {
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, end, time / duration);
            yield return null;
        }
        cg.alpha = end;
    }

    private IEnumerator FadeOutAndDestroy(CanvasGroup cg, float duration)
    {
        yield return FadeCanvasGroup(cg, 1, 0, duration);
        Destroy(cg.gameObject);
    }

    // ✅ Full Reset
    public void ResetHelicopter()
    {
        // Stop HelicopterAnimation completely
        HelicopterAnimation anim = GetComponent<HelicopterAnimation>();
        if (anim != null)
            anim.StopAllAnimations();

        // Reset transform
        transform.position = originalPosition;
        transform.rotation = originalRotation;
        transform.localScale = originalScale;

        // Hide trivia
        if (triviaInstance != null)
        {
            CanvasGroup cg = triviaInstance.GetComponent<CanvasGroup>();
            if (cg != null) StartCoroutine(FadeOutAndDestroy(cg, fadeDuration));
            triviaInstance = null;
            isTriviaVisible = false;
        }

        // Stop helicopter sound in AudioController
        AudioController.Stop("Helicopter", fadeDuration);

        // Stop local AudioSource if assigned
        if (heliAudio != null) heliAudio.Stop();
    }
}
