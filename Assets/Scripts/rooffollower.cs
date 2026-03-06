using UnityEngine;

public class RoofFollower : MonoBehaviour
{
    public Transform xrOrigin;

    private float initialBuildingY;
    private float initialPlayerY;
    private float offset;

    void Start()
    {
        initialBuildingY = transform.position.y;
        initialPlayerY = xrOrigin.position.y;
        offset = initialPlayerY - initialBuildingY;
    }

    void Update()
    {
        float targetY = xrOrigin.position.y - offset;

        transform.position = new Vector3(
            transform.position.x,
            targetY,
            transform.position.z
        );
    }
}