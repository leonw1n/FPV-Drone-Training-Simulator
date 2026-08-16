using UnityEngine;

public class CourseManager : MonoBehaviour
{
    public static CourseManager Instance;

    private int nextGate = 1;

    private bool courseStarted = false;
    private bool courseFinished = false;

    private float startTime;
    private float finishTime;

    public int NextGate => nextGate;
    public bool CourseStarted => courseStarted;
    public bool CourseFinished => courseFinished;

    public float ElapsedTime
    {
        get
        {
            if (courseFinished)
                return finishTime;

            if (courseStarted)
                return Time.time - startTime;

            return 0f;
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    public void GatePassed(int gateNumber)
    {
        if (courseFinished)
            return;

        if (gateNumber != nextGate)
            return;

        if (!courseStarted)
        {
            courseStarted = true;
            startTime = Time.time;

            Debug.Log("Course started!");
        }

        Debug.Log("Gate " + gateNumber + " passed!");

        nextGate++;

        if (gateNumber == 5)
        {
            courseFinished = true;
            finishTime = Time.time - startTime;

            Debug.Log(
                "COURSE COMPLETE! Time: "
                + finishTime.ToString("F2")
                + " seconds"
            );
        }
        else
        {
            Debug.Log("Next Gate: " + nextGate);
        }
    }

    public void ResetCourse()
    {
        nextGate = 1;

        courseStarted = false;
        courseFinished = false;

        startTime = 0f;
        finishTime = 0f;

        Debug.Log("Course reset.");
    }
}