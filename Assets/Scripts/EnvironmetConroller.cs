using UnityEngine;

public class EnvironmentController : MonoBehaviour
{
    [Header("References")]
    public Transform xrOrigin;        // Drag XR Origin here
    public AudioSource windAudio;     // Drag WindAudio object here

    private Transform cameraTransform;
    private Vector3 originalCamPos;

    [Header("Height Settings")]
    public float minHeight = 0f;
    public float maxHeight = 300f;

    [Header("Fog Settings")]
    public float minFog = 0.0005f;
    public float maxFog = 0.02f;

    [Header("Wind Settings")]
    public float minWindVolume = 0.1f;
    public float maxWindVolume = 1f;

    [Header("Camera Shake")]
    public float shakeStartHeight = 120f;
    public float shakeAmount = 0.05f;

    void Start()
    {
        // Get camera automatically
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
            originalCamPos = cameraTransform.localPosition;
        }
    }

    void Update()
    {
        if (xrOrigin == null) return;

        float height = xrOrigin.position.y;

        // Normalize height between 0 and 1
        float t = Mathf.InverseLerp(minHeight, maxHeight, height);

        // -------- FOG --------
        RenderSettings.fogDensity = Mathf.Lerp(minFog, maxFog, t);

        // -------- WIND SOUND --------
        if (windAudio != null)
        {
            windAudio.volume = Mathf.Lerp(minWindVolume, maxWindVolume, t);
        }

        // -------- CAMERA SHAKE --------
        if (cameraTransform != null)
        {
            if (height > shakeStartHeight)
            {
                Vector3 shake = Random.insideUnitSphere * shakeAmount;
                cameraTransform.localPosition = originalCamPos + shake;
            }
            else
            {
                cameraTransform.localPosition = originalCamPos;
            }
        }
    }
}