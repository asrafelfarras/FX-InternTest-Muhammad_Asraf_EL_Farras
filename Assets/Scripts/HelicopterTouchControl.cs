using UnityEngine;

public class HelicopterTouchControl : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 0.2f;

    [Header("Zoom Settings")]
    public float zoomSpeed = 0.01f;
    [Tooltip("Minimum scale (make this super small if you want tiny size)")]
    public float minScale = 0.05f; // 🔽 very small minimum size
    public float maxScale = 3.0f;

    private Vector3 initialScale;
    private float previousPinchDistance = 0f;
    private bool isPinching = false;

    private Vector3 lastMousePosition;

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouseInput();
#else
        HandleTouchInput();
#endif
    }

    void HandleMouseInput()
    {
        // Rotate with left mouse drag
        if (Input.GetMouseButton(0))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            transform.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);
        }

        lastMousePosition = Input.mousePosition;

        // Zoom with scroll wheel
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            float scaleFactor = 1 + scroll * 8f * zoomSpeed;
            Vector3 newScale = transform.localScale * scaleFactor;
            newScale = ClampScale(newScale);
            transform.localScale = newScale;
        }
    }

    void HandleTouchInput()
    {
        // 1 finger = rotate
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                transform.Rotate(Vector3.up, -touch.deltaPosition.x * rotationSpeed, Space.World);
            }

            isPinching = false;
        }

        // 2 fingers = pinch zoom
        else if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);

            float currentDistance = Vector2.Distance(t1.position, t2.position);

            if (!isPinching)
            {
                isPinching = true;
                previousPinchDistance = currentDistance;
                initialScale = transform.localScale;
            }
            else
            {
                float deltaDistance = currentDistance - previousPinchDistance;
                float scaleFactor = 1 + deltaDistance * zoomSpeed * 0.01f;

                Vector3 newScale = transform.localScale * scaleFactor;
                transform.localScale = ClampScale(newScale);

                previousPinchDistance = currentDistance;
            }
        }
        else
        {
            isPinching = false;
        }
    }

    Vector3 ClampScale(Vector3 scale)
    {
        float clamped = Mathf.Clamp(scale.x, minScale, maxScale);
        return new Vector3(clamped, clamped, clamped);
    }
}
