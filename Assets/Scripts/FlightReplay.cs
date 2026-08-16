using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FlightReplay : MonoBehaviour
{
    [Header("References")]
    public DroneController drone;
    public FlightRecorder recorder;
    public InputActionAsset controls;

    [Header("Replay")]
    public float replaySpeed = 1f;

    [SerializeField]
    private bool isReplaying = false;

    private Rigidbody rb;
    private InputAction replayAction;

    private int frameIndex;
    private float replayTime;

    private bool previousIsKinematic;
    private bool previousUseGravity;

    public bool IsReplaying => isReplaying;

    private void Awake()
    {
        if (drone != null)
        {
            rb = drone.GetComponent<Rigidbody>();
        }

        if (controls != null)
        {
            InputActionMap droneMap =
                controls.FindActionMap("Drone");

            replayAction =
                droneMap.FindAction("Replay");
        }
    }

    private void Update()
    {
        if (!isReplaying)
        {
            if (replayAction != null &&
                replayAction.WasPressedThisFrame())
            {
                StartReplay();
            }

            return;
        }

        UpdateReplay();
    }

    private void StartReplay()
    {
        if (drone == null ||
            recorder == null ||
            rb == null)
        {
            Debug.LogWarning(
                "FlightReplay is missing references."
            );

            return;
        }

        List<FlightRecorder.FlightFrame> frames =
            recorder.RecordedFrames;

        if (frames == null || frames.Count < 2)
        {
            Debug.LogWarning(
                "No recorded flight available."
            );

            return;
        }

        isReplaying = true;

        replayTime = 0f;
        frameIndex = 0;

        drone.IsReplaying = true;

        // Save current physics settings.
        previousIsKinematic = rb.isKinematic;
        previousUseGravity = rb.useGravity;

        // Stop current movement.
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Replay controls the drone instead of physics.
        rb.isKinematic = true;
        rb.useGravity = false;

        FlightRecorder.FlightFrame firstFrame =
            frames[0];

        drone.transform.SetPositionAndRotation(
            firstFrame.position,
            firstFrame.rotation
        );

        Debug.Log("Flight replay started.");
    }

    private void UpdateReplay()
    {
        List<FlightRecorder.FlightFrame> frames =
            recorder.RecordedFrames;

        replayTime +=
            Time.deltaTime * replaySpeed;

        // Move forward through recorded frames.
        while (
            frameIndex < frames.Count - 2 &&
            replayTime >= frames[frameIndex + 1].time
        )
        {
            frameIndex++;
        }

        // Replay finished.
        if (replayTime >= frames[frames.Count - 1].time)
        {
            FlightRecorder.FlightFrame finalFrame =
                frames[frames.Count - 1];

            drone.transform.SetPositionAndRotation(
                finalFrame.position,
                finalFrame.rotation
            );

            StopReplay();

            return;
        }

        FlightRecorder.FlightFrame frameA =
            frames[frameIndex];

        FlightRecorder.FlightFrame frameB =
            frames[frameIndex + 1];

        float frameDuration =
            frameB.time - frameA.time;

        float t = 0f;

        if (frameDuration > 0f)
        {
            t =
                (replayTime - frameA.time) /
                frameDuration;
        }

        t = Mathf.Clamp01(t);

        Vector3 replayPosition =
            Vector3.Lerp(
                frameA.position,
                frameB.position,
                t
            );

        Quaternion replayRotation =
            Quaternion.Slerp(
                frameA.rotation,
                frameB.rotation,
                t
            );

        drone.transform.SetPositionAndRotation(
            replayPosition,
            replayRotation
        );
    }

    private void StopReplay()
    {
        isReplaying = false;

        rb.isKinematic =
            previousIsKinematic;

        rb.useGravity =
            previousUseGravity;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        drone.IsReplaying = false;

        Debug.Log("Flight replay finished.");
    }
}