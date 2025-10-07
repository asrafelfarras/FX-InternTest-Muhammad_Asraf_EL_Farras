using CS.AudioToolkit;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HelicopterAnimation : MonoBehaviour
{
    [Header("🎮 References")]
    public GameObject topPropeller;
    public GameObject backPropeller;
    public Button flyButton;
    public string helicopterSoundName = "Helicopter";

    [Header("📘 Model Orientation")]
    public Vector3 modelForward = Vector3.forward;

    [Header("✈️ Flight Settings")]
    public float takeoffHeight = 2f;
    public float flightRadius = 3f;
    public int waypointCount = 4;
    public float flightDurationPerLeg = 3f;
    public float takeoffDuration = 2f;
    public float landingDuration = 2f;

    [Header("⚙️ Animation Settings")]
    public float propellerMaxSpeed = 1000f;
    public float propellerAccelerationTime = 2f;
    public float propellerDecelerationTime = 2f;
    public float leanAngle = 15f;
    public float leanDuration = 0.5f;
    public float rotationSmooth = 10f;

    [Header("📱 Touch Controls")]
    public float rotationSpeed = 0.2f;
    public float scaleSpeed = 0.01f;
    public float minScale = 0.05f;
    public float maxScale = 3f;

    [Header("🔊 Audio Settings")]
    public float fadeDuration = 1f;

    private Vector3 originalPos;
    private Quaternion currentBaseRotation;
    private Vector3 originalForwardWorld;
    private bool isFlying = false;
    private float topSpeed = 0f;
    private float backSpeed = 0f;
    private string currentAudio = "";

    // Touch vars
    private bool isRotating = false;
    private Vector2 lastTouchPos;
    private float initialPinchDist;
    private Vector3 initialScale;

    void Start()
    {
        originalPos = transform.position;
        currentBaseRotation = transform.rotation;
        originalForwardWorld = (currentBaseRotation * modelForward.normalized).normalized;

        if (flyButton != null)
            flyButton.onClick.AddListener(StartFlight);
    }

    void Update()
    {
        HandleTouchControls();

        // 🔄 Propeller spin
        if (topPropeller != null)
            topPropeller.transform.Rotate(Vector3.up * topSpeed * Time.deltaTime, Space.Self);
        if (backPropeller != null)
            backPropeller.transform.Rotate(Vector3.forward * backSpeed * Time.deltaTime, Space.Self);
    }

    void HandleTouchControls()
    {
        if (isFlying) return; // ❌ Disable rotation/scale while flying

#if UNITY_EDITOR
        // Mouse hybrid controls
        if (Input.GetMouseButtonDown(0))
        {
            lastTouchPos = Input.mousePosition;
            isRotating = true;
        }
        else if (Input.GetMouseButton(0) && isRotating)
        {
            Vector2 delta = (Vector2)Input.mousePosition - lastTouchPos;
            lastTouchPos = Input.mousePosition;
            transform.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);
            currentBaseRotation = transform.rotation;
        }
        else if (Input.GetMouseButtonUp(0))
            isRotating = false;

        // Scroll for scale
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            float scaleFactor = 1f + scroll * 10f * scaleSpeed;
            Vector3 newScale = transform.localScale * scaleFactor;
            float clamped = Mathf.Clamp(newScale.x, minScale, maxScale);
            transform.localScale = new Vector3(clamped, clamped, clamped);
        }
#else
        // Mobile touch controls
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
            {
                lastTouchPos = t.position;
                isRotating = true;
            }
            else if (t.phase == TouchPhase.Moved && isRotating)
            {
                Vector2 delta = t.deltaPosition;
                transform.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);
                currentBaseRotation = transform.rotation;
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                isRotating = false;
        }
        else if (Input.touchCount == 2)
        {
            isRotating = false; // Disable rotation during pinch
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);
            float currentDist = Vector2.Distance(t1.position, t2.position);

            if (t1.phase == TouchPhase.Began || t2.phase == TouchPhase.Began)
            {
                initialPinchDist = currentDist;
                initialScale = transform.localScale;
            }
            else if (t1.phase == TouchPhase.Moved || t2.phase == TouchPhase.Moved)
            {
                if (Mathf.Approximately(initialPinchDist, 0)) return;
                float scaleFactor = currentDist / initialPinchDist;
                Vector3 newScale = initialScale * scaleFactor;
                float clamped = Mathf.Clamp(newScale.x, minScale, maxScale);
                transform.localScale = new Vector3(clamped, clamped, clamped);
            }
        }
#endif
    }

    void StartFlight()
    {
        if (isFlying) return;
        isFlying = true;

        StartCoroutine(PlayHelicopterLoop());

        LeanTween.value(gameObject, 0f, propellerMaxSpeed, propellerAccelerationTime).setOnUpdate((float val) =>
        {
            topSpeed = val;
            backSpeed = val;
        }).setOnComplete(() =>
        {
            LeanTween.moveY(gameObject, originalPos.y + takeoffHeight, takeoffDuration)
                .setEaseOutQuad().setOnComplete(() =>
                {
                    Vector3[] waypoints = GenerateWaypoints(originalPos, flightRadius, waypointCount);
                    FlyToWaypoint(waypoints, 0);
                });
        });
    }

    Vector3[] GenerateWaypoints(Vector3 center, float radius, int count)
    {
        Vector3[] points = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            float angle = i * Mathf.PI * 2 / count;
            Vector3 localOffset = new Vector3(Mathf.Sin(angle) * radius, takeoffHeight, Mathf.Cos(angle) * radius);
            points[i] = center + currentBaseRotation * localOffset;
        }
        return points;
    }

    void FlyToWaypoint(Vector3[] waypoints, int index)
    {
        if (index >= waypoints.Length)
        {
            ReturnToOrigin();
            return;
        }

        Vector3 target = waypoints[index];
        float moveDuration = flightDurationPerLeg;

        LeanTween.move(gameObject, target, moveDuration).setEaseInOutSine().setOnUpdate((float _) =>
        {
            UpdateRotationTowards(target, leanAngle);
        }).setOnComplete(() =>
        {
            LeanTween.rotateLocal(gameObject, Vector3.zero, leanDuration).setEaseInOutSine();
            FlyToWaypoint(waypoints, index + 1);
        });
    }

    void ReturnToOrigin()
    {
        LeanTween.rotateLocal(gameObject, new Vector3(-leanAngle, 0f, 0f), leanDuration).setEaseInOutSine();

        LeanTween.move(gameObject, originalPos, landingDuration).setEaseInOutSine().setOnUpdate((float _) =>
        {
            UpdateRotationTowards(originalPos, -leanAngle);
        }).setOnComplete(() =>
        {
            LeanTween.rotateLocal(gameObject, Vector3.zero, leanDuration).setEaseInOutSine();

            LeanTween.value(gameObject, propellerMaxSpeed, 0f, propellerDecelerationTime).setOnUpdate((float val) =>
            {
                topSpeed = val;
                backSpeed = val;
            }).setOnComplete(() =>
            {
                isFlying = false;
                StartCoroutine(FadeOutHelicopterSound());
            });
        });
    }

    void UpdateRotationTowards(Vector3 target, float appliedLeanAngle)
    {
        Vector3 flatDir = target - transform.position;
        flatDir.y = 0f;
        if (flatDir.sqrMagnitude < 0.0001f) return;
        flatDir.Normalize();

        Quaternion rotToDir = Quaternion.FromToRotation(originalForwardWorld, flatDir);
        Quaternion desiredBaseRotation = rotToDir * currentBaseRotation;
        Quaternion desiredLeanRotation = desiredBaseRotation * Quaternion.Euler(appliedLeanAngle, 0f, 0f);

        transform.rotation = Quaternion.Slerp(transform.rotation, desiredLeanRotation, Time.deltaTime * rotationSmooth);
    }

    IEnumerator PlayHelicopterLoop()
    {
        if (!string.IsNullOrEmpty(currentAudio))
        {
            AudioController.Stop(currentAudio, fadeDuration);
            yield return new WaitForSeconds(fadeDuration);
        }

        currentAudio = helicopterSoundName;
        AudioController.Play(helicopterSoundName);
    }

    IEnumerator FadeOutHelicopterSound()
    {
        if (!string.IsNullOrEmpty(currentAudio))
        {
            AudioController.Stop(currentAudio, fadeDuration);
            yield return new WaitForSeconds(fadeDuration);
            currentAudio = "";
        }
    }

    // Stop animation & reset propellers
    public void StopAllAnimations()
    {
        LeanTween.cancel(gameObject);
        topSpeed = 0f;
        backSpeed = 0f;
        if (topPropeller != null) topPropeller.transform.localRotation = Quaternion.identity;
        if (backPropeller != null) backPropeller.transform.localRotation = Quaternion.identity;
        isFlying = false;

        if (!string.IsNullOrEmpty(currentAudio))
        {
            AudioController.Stop(currentAudio, fadeDuration);
            currentAudio = "";
        }
    }
}
