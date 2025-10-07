using UnityEngine;
using UnityEngine.UI;

public class HelicopterTrivia : MonoBehaviour
{
    [Header("🎮 References")]
    public Transform helicopter;    // Helicopter object
    public Transform anchor;        // Optional anchor point
    public Camera mainCamera;       // Usually your AR or main camera
    public Graphic triviaGraphic;   // The UI element to fade (Image/Text/etc.)

    [Header("⚙️ Settings")]
    public float sideOffset = 1.5f;     // How far to the right of the anchor/helicopter
    public float verticalOffset = 0.5f; // How high above anchor/helicopter
    public float fadeDuration = 0.5f;

    private bool isVisible = false;
    private bool isFading = false;
    private Color originalColor;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (triviaGraphic != null)
        {
            originalColor = triviaGraphic.color;
            Color c = originalColor;
            c.a = 0;
            triviaGraphic.color = c;
            triviaGraphic.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (helicopter == null || mainCamera == null) return;

        // Base position (anchor if assigned, else helicopter)
        Vector3 basePos = (anchor != null) ? anchor.position : helicopter.position;

        // Offset direction (right of anchor or helicopter)
        Vector3 rightDir = (anchor != null) ? anchor.right.normalized : helicopter.right.normalized;

        Vector3 upDir = Vector3.up;

        // Final position
        Vector3 targetPos = basePos + rightDir * sideOffset + upDir * verticalOffset;

        // Smooth movement
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 10f);

        // Face the camera
        transform.LookAt(mainCamera.transform);
        transform.Rotate(0, 180f, 0);

        // 🖐 Hybrid input: touch for mobile
        HandleTouchInput();
    }

    void OnMouseDown()
    {
        ToggleTrivia();
    }

    void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);

            if (t.phase == TouchPhase.Began)
            {
                Ray ray = mainCamera.ScreenPointToRay(t.position);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.transform == transform)
                        ToggleTrivia();
                }
            }
        }
    }

    public void ToggleTrivia()
    {
        if (isFading) return;

        if (isVisible)
            HideTrivia();
        else
            ShowTrivia();
    }

    public void ShowTrivia()
    {
        if (triviaGraphic == null) return;

        triviaGraphic.gameObject.SetActive(true);
        isFading = true;
        isVisible = true;

        Color c = triviaGraphic.color;
        c.a = 0;
        triviaGraphic.color = c;

        LeanTween.value(gameObject, 0f, 1f, fadeDuration)
            .setOnUpdate((float val) =>
            {
                Color nc = triviaGraphic.color;
                nc.a = val * originalColor.a;
                triviaGraphic.color = nc;
            })
            .setEaseInOutSine()
            .setOnComplete(() => isFading = false);
    }

    public void HideTrivia()
    {
        if (triviaGraphic == null) return;

        isFading = true;

        LeanTween.value(gameObject, triviaGraphic.color.a, 0f, fadeDuration)
            .setOnUpdate((float val) =>
            {
                Color nc = triviaGraphic.color;
                nc.a = val;
                triviaGraphic.color = nc;
            })
            .setEaseInOutSine()
            .setOnComplete(() =>
            {
                triviaGraphic.gameObject.SetActive(false);
                isVisible = false;
                isFading = false;
            });
    }
}
