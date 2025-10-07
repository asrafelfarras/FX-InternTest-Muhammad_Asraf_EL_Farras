using UnityEngine;

public class HelicopterController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 2f;
    public float leanAmount = 15f;

    [Header("Propeller Settings")]
    public Transform topPropeller;
    public Transform backPropeller;
    public float topPropellerSpeed = 1500f;
    public float backPropellerSpeed = 1200f;

    [Header("Customization")]
    [Tooltip("Choose which axis points forward for the helicopter.")]
    public Vector3 forwardAxis = new Vector3(0, 0, 1); // Z+ forward by default
    public Vector3 upAxis = new Vector3(0, 1, 0);      // Y+ up by default

    private Vector3 inputDirection;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }

    void Update()
    {
        HandleInput();
        RotatePropellers();
        MoveHelicopter();
    }

    void HandleInput()
    {
        inputDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
    }

    void RotatePropellers()
    {
        if (topPropeller)
            topPropeller.Rotate(Vector3.up, topPropellerSpeed * Time.deltaTime, Space.Self);

        if (backPropeller)
            backPropeller.Rotate(Vector3.right, backPropellerSpeed * Time.deltaTime, Space.Self);
    }

    void MoveHelicopter()
    {
        if (inputDirection.sqrMagnitude > 0.01f)
        {
            // Direction based on custom forward axis
            Vector3 forward = transform.TransformDirection(forwardAxis.normalized);
            Vector3 right = Vector3.Cross(upAxis.normalized, forward).normalized;

            Vector3 moveDir = (right * inputDirection.x + forward * inputDirection.z).normalized;
            transform.position += moveDir * moveSpeed * Time.deltaTime;

            // Lean effect
            Quaternion targetRot = Quaternion.LookRotation(moveDir, upAxis);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);

            // Apply tilt for leaning
            float tiltZ = -inputDirection.x * leanAmount;
            float tiltX = inputDirection.z * leanAmount;
            transform.rotation *= Quaternion.Euler(tiltX, 0, tiltZ);
        }
        else
        {
            // Smoothly return to original rotation
            transform.rotation = Quaternion.Lerp(transform.rotation, originalRotation, Time.deltaTime * rotationSpeed);
        }
    }

    public void ResetPosition()
    {
        transform.position = originalPosition;
        transform.rotation = originalRotation;
    }
}
