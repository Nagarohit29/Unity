using UnityEngine;

public class CityScaler : MonoBehaviour
{
    public Transform xrOrigin;        // XR Rig reference
    public float startHeight = 230f;  // Rooftop height
    public float scaleSensitivity = 0.002f;

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        if (xrOrigin == null) return;

        float heightDifference = xrOrigin.position.y - startHeight;

        // Calculate scale factor
        float scaleFactor = 1 - (heightDifference * scaleSensitivity);

        // Clamp to avoid negative or too small values
        scaleFactor = Mathf.Clamp(scaleFactor, 0.3f, 1f);

        transform.localScale = initialScale * scaleFactor;
    }
}