using UnityEngine;
using System.Collections;

public class HeightController : MonoBehaviour
{
    [Header("Exposure Settings")]
    public float startHeight = 230f;      // Rooftop start
    public float stepHeight = 5f;         // Height increase per step
    public float moveSpeed = 2f;          // Movement speed
    public float maxHeight = 300f;        // Safety limit

    private float targetHeight;
    private bool canIncrease = true;

    void Start()
    {
        // Start player at rooftop level
        Vector3 pos = transform.position;
        pos.y = startHeight;
        transform.position = pos;

        targetHeight = startHeight;
    }

    void Update()
    {
        // Smooth movement toward target height
        Vector3 pos = transform.position;
        pos.y = Mathf.Lerp(pos.y, targetHeight, Time.deltaTime * moveSpeed);
        transform.position = pos;

        // -------- Keyboard testing (Editor only) --------
        // These controls will NOT run in Quest build
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Alpha1))
            IncreaseExposure();

        if (Input.GetKeyDown(KeyCode.Alpha2))
            HoldExposure();

        if (Input.GetKeyDown(KeyCode.Alpha3))
            DecreaseExposure();
#endif
    }

    // --------- THERAPY CONTROLS ---------

    public void IncreaseExposure()
    {
        if (!canIncrease) return;

        targetHeight += stepHeight;

        // Clamp to safety limit
        targetHeight = Mathf.Clamp(targetHeight, startHeight, maxHeight);

        canIncrease = false;
        StartCoroutine(PauseBetweenSteps());
    }

    public void HoldExposure()
    {
        // Freeze immediately at current height
        targetHeight = transform.position.y;

        StopAllCoroutines();
        canIncrease = true;
    }

    public void DecreaseExposure()
    {
        // Safety fallback to start height
        targetHeight = startHeight;

        StopAllCoroutines();
        canIncrease = true;
    }

    // Pause between increases (therapy pacing)
    IEnumerator PauseBetweenSteps()
    {
        yield return new WaitForSeconds(2f);
        canIncrease = true;
    }

    // Used by Environment / other systems
    public float GetCurrentHeight()
    {
        return transform.position.y;
    }
}