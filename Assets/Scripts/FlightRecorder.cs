using System.Collections.Generic;
using UnityEngine;

public class FlightRecorder : MonoBehaviour
{
    [System.Serializable]
    public class FlightFrame
    {
        public float time;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 velocity;
        public float speed;
        public float throttle;
    }

    [Header("References")]
    public DroneController drone;
    public CourseManager courseManager;

    [Header("Recording")]
    public bool isRecording;

    private List<FlightFrame> recordedFrames =
        new List<FlightFrame>();

    private float recordingStartTime;

    private bool previousCourseStarted = false;
    private bool previousCourseFinished = false;

    public List<FlightFrame> RecordedFrames => recordedFrames;

    private void FixedUpdate()
    {
        if (drone == null || courseManager == null)
            return;

        // Course just started.
        if (courseManager.CourseStarted &&
            !previousCourseStarted)
        {
            StartRecording();
        }

        // Record while course is active.
        if (isRecording &&
            !courseManager.CourseFinished)
        {
            RecordFrame();
        }

        // Course just finished.
        if (courseManager.CourseFinished &&
            !previousCourseFinished)
        {
            RecordFrame();
            StopRecording();
        }

        previousCourseStarted =
            courseManager.CourseStarted;

        previousCourseFinished =
            courseManager.CourseFinished;
    }

    private void StartRecording()
    {
        recordedFrames.Clear();

        recordingStartTime = Time.time;

        isRecording = true;

        Debug.Log("Flight recording started.");
    }

    private void RecordFrame()
    {
        Rigidbody rb =
            drone.GetComponent<Rigidbody>();

        FlightFrame frame =
            new FlightFrame();

        frame.time =
            Time.time - recordingStartTime;

        frame.position =
            drone.transform.position;

        frame.rotation =
            drone.transform.rotation;

        frame.velocity =
            rb.linearVelocity;

        frame.speed =
            rb.linearVelocity.magnitude;

        frame.throttle =
            drone.CurrentThrottle;

        recordedFrames.Add(frame);
    }

    private void StopRecording()
    {
        isRecording = false;

        PrintFlightSummary();
    }

    private void PrintFlightSummary()
    {
        if (recordedFrames.Count == 0)
            return;

        float maxSpeed = 0f;
        float totalSpeed = 0f;

        foreach (FlightFrame frame in recordedFrames)
        {
            totalSpeed += frame.speed;

            if (frame.speed > maxSpeed)
                maxSpeed = frame.speed;
        }

        float averageSpeed =
            totalSpeed / recordedFrames.Count;

        float duration =
            recordedFrames[
                recordedFrames.Count - 1
            ].time;

        Debug.Log(
            "----- FLIGHT SUMMARY -----\n" +
            "Duration: " +
            duration.ToString("F2") +
            " seconds\n" +

            "Samples: " +
            recordedFrames.Count +
            "\n" +

            "Average Speed: " +
            averageSpeed.ToString("F2") +
            " m/s\n" +

            "Max Speed: " +
            maxSpeed.ToString("F2") +
            " m/s"
        );
    }
    public void ResetRecording()
    {
        isRecording = false;

        recordedFrames.Clear();

        recordingStartTime = 0f;

        previousCourseStarted = false;
        previousCourseFinished = false;

        Debug.Log("Flight recording cleared.");
    }
}