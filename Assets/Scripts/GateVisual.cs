using UnityEngine;

public class GateVisual : MonoBehaviour
{
    [Header("Gate")]
    public int gateNumber;

    [Header("Materials")]
    public Material inactiveMaterial;
    public Material activeMaterial;

    private Renderer[] gateRenderers;

    private void Awake()
    {
        gateRenderers = GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        if (CourseManager.Instance == null)
            return;

        bool isActive =
            CourseManager.Instance.NextGate == gateNumber &&
            !CourseManager.Instance.CourseFinished;

        Material targetMaterial =
            isActive ? activeMaterial : inactiveMaterial;

        foreach (Renderer gateRenderer in gateRenderers)
        {
            // Do not change the invisible trigger.
            if (gateRenderer.gameObject.name.Contains("Trigger"))
                continue;

            gateRenderer.sharedMaterial = targetMaterial;
        }
    }
}