using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("References")]
    public DroneController drone;
    public CourseManager courseManager;
    public TMP_Text flightInfoText;

    private Rigidbody droneRigidbody;

    private void Start()
    {
        if (drone != null)
        {
            droneRigidbody = drone.GetComponent<Rigidbody>();
        }
    }

    private void Update()
    {
        if (drone == null ||
            courseManager == null ||
            flightInfoText == null)
        {
            return;
        }

        if (droneRigidbody == null)
        {
            droneRigidbody = drone.GetComponent<Rigidbody>();

            if (droneRigidbody == null)
                return;
        }

        float throttlePercent =
            drone.CurrentThrottle * 100f;

        float speed =
            droneRigidbody.linearVelocity.magnitude;

        float elapsedTime =
            courseManager.ElapsedTime;

        int displayedGate =
            Mathf.Clamp(
                courseManager.NextGate,
                1,
                5
            );

        if (courseManager.CourseFinished)
        {
            flightInfoText.text =
                "FPV TRAINING\n\n" +

                "THROTTLE  " +
                throttlePercent.ToString("F0") +
                "%\n" +

                "TARGET    COMPLETE\n" +

                "TIME      " +
                elapsedTime.ToString("F2") +
                "s\n" +

                "SPEED     " +
                speed.ToString("F1") +
                " m/s\n\n" +

                "COURSE COMPLETE\n\n" +

                "R  RESET\n" +
                "P  REPLAY";
        }
        else
        {
            flightInfoText.text =
                "FPV TRAINING\n\n" +

                "THROTTLE  " +
                throttlePercent.ToString("F0") +
                "%\n" +

                "TARGET    GATE " +
                displayedGate +
                " / 5\n" +

                "TIME      " +
                elapsedTime.ToString("F2") +
                "s\n" +

                "SPEED     " +
                speed.ToString("F1") +
                " m/s\n\n" +

                "R  RESET\n" +
                "P  REPLAY";
        }
    }
}