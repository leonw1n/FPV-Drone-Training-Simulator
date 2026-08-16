using UnityEngine;

public class GateTrigger : MonoBehaviour
{
    public int gateNumber;

    private void OnTriggerEnter(Collider other)
    {
        DroneController drone =
            other.GetComponentInParent<DroneController>();

        if (drone == null)
            return;

        CourseManager.Instance.GatePassed(gateNumber);
    }
}