using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("Systems")]
    public CourseManager courseManager;
    public FlightRecorder flightRecorder;

    [Header("Input")]
    public InputActionAsset controls;

    [Header("Throttle")]
    public float maxThrust = 20f;
    public float throttleChangeSpeed = 0.5f;

    [Range(0f, 1f)]
    [SerializeField]
    private float currentThrottle = 0f;
    public float CurrentThrottle => currentThrottle;

    [Header("Rotation Rates")]
    public float maxPitchRate = 180f;
    public float maxRollRate = 180f;
    public float maxYawRate = 120f;

    [Header("Rate Controller")]
    public float rateGain = 8f;
    public float maxAngularAcceleration = 30f;

    [Header("Speed")]
    public float maxSpeed = 8f;
    public bool IsReplaying { get; set; } = false;

    private Rigidbody rb;

    private InputActionMap droneMap;
    private InputAction throttleAction;
    private InputAction pitchAction;
    private InputAction rollAction;
    private InputAction yawAction;
    private InputAction resetAction;

    private Vector3 startingPosition;
    private Quaternion startingRotation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        startingPosition = transform.position;
        startingRotation = transform.rotation;

        droneMap = controls.FindActionMap("Drone");

        throttleAction = droneMap.FindAction("Throttle");
        pitchAction = droneMap.FindAction("Pitch");
        rollAction = droneMap.FindAction("Roll");
        yawAction = droneMap.FindAction("Yaw");
        resetAction = droneMap.FindAction("Reset");

        rb.maxAngularVelocity = 20f;
    }

    private void OnEnable()
    {
        droneMap?.Enable();
    }

    private void OnDisable()
    {
        droneMap?.Disable();
    }

    private void Update()
    {
        if (IsReplaying)
            return;

        if (resetAction.WasPressedThisFrame())
        {
            ResetDrone();
        }
    }

    private void LimitSpeed()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity =
                rb.linearVelocity.normalized * maxSpeed;
        }
    }

    private void FixedUpdate()
    {
        if (IsReplaying)
            return;

        float throttleInput = throttleAction.ReadValue<float>();
        float pitchInput = pitchAction.ReadValue<float>();
        float rollInput = rollAction.ReadValue<float>();
        float yawInput = yawAction.ReadValue<float>();

        UpdateThrottle(throttleInput);

        ApplyThrust();

        ApplyRateController(
            pitchInput,
            rollInput,
            yawInput
        );

        LimitSpeed();
    }



    private void UpdateThrottle(float input)
    {
        currentThrottle +=
            input *
            throttleChangeSpeed *
            Time.fixedDeltaTime;

        currentThrottle = Mathf.Clamp01(currentThrottle);
    }

    private void ApplyThrust()
    {
        rb.AddRelativeForce(
            Vector3.up * currentThrottle * maxThrust,
            ForceMode.Force
        );
    }

    private void ApplyRateController(
        float pitchInput,
        float rollInput,
        float yawInput)
    {
        // Convert requested degrees/sec into radians/sec.
        Vector3 desiredLocalAngularVelocity = new Vector3(
            pitchInput * maxPitchRate * Mathf.Deg2Rad,
            yawInput * maxYawRate * Mathf.Deg2Rad,
            -rollInput * maxRollRate * Mathf.Deg2Rad
        );

        // Rigidbody angular velocity is world-space.
        // Convert it into the drone's local coordinate system.
        Vector3 currentLocalAngularVelocity =
            transform.InverseTransformDirection(rb.angularVelocity);

        Vector3 rateError =
            desiredLocalAngularVelocity -
            currentLocalAngularVelocity;

        Vector3 requestedAcceleration =
            rateError * rateGain;

        requestedAcceleration = Vector3.ClampMagnitude(
            requestedAcceleration,
            maxAngularAcceleration
        );

        rb.AddRelativeTorque(
            requestedAcceleration,
            ForceMode.Acceleration
        );
    }

    private void ResetDrone()
    {
        currentThrottle = 0f;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = startingPosition;
        rb.rotation = startingRotation;

        if (courseManager != null)
        {
            courseManager.ResetCourse();
        }

        if (flightRecorder != null)
        {
            flightRecorder.ResetRecording();
        }

        Debug.Log("Training run reset.");
    }
}