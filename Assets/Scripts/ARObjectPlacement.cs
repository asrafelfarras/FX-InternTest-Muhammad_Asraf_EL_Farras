using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARObjectPlacement : MonoBehaviour
{
    [Header("Prefab to place")]
    public GameObject helicopterPrefab;

    private GameObject spawnedHelicopter;
    private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        // If user doesn't touch screen, skip
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        // Only detect when the touch begins
        if (touch.phase != TouchPhase.Began)
            return;

        // Raycast from touch position into the AR world
        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            // Get the first detected plane hit
            Pose hitPose = hits[0].pose;

            // If helicopter not yet spawned, create it
            if (spawnedHelicopter == null)
            {
                spawnedHelicopter = Instantiate(helicopterPrefab, hitPose.position, hitPose.rotation);
            }
            else
            {
                // If already spawned, move it to new position
                spawnedHelicopter.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
            }
        }
    }
}
