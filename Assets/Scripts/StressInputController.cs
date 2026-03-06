using UnityEngine;

public class StressInputController : MonoBehaviour
{
    public HeightController heightController;

    [Range(0f, 1f)]
    public float stressLevel = 0f;

    public float lowThreshold = 0.3f;
    public float highThreshold = 0.7f;

    void Update()
    {
        // --- Simulate stress manually ---
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            stressLevel = 0.2f;   // Calm
            ApplyTherapyDecision();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            stressLevel = 0.5f;   // Moderate
            ApplyTherapyDecision();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            stressLevel = 0.9f;   // High stress
            ApplyTherapyDecision();
        }
    }

    void ApplyTherapyDecision()
    {
        if (heightController == null) return;

        if (stressLevel < lowThreshold)
        {
            heightController.IncreaseExposure();
        }
        else if (stressLevel > highThreshold)
        {
            heightController.DecreaseExposure();
        }
        else
        {
            heightController.HoldExposure();
        }
    }
}