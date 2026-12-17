using UnityEngine;

public class MapFollower : MonoBehaviour
{
    public RectTransform mapTransform; // Reference to the map RectTransform
    private Vector3 initialLocalPos;
    private Vector3 mapInitialPos;

    void Start()
    {
        // Store initial positions
        if (mapTransform == null)
        {
            Debug.LogError("MapFollower: Map Transform not assigned.");
            return;
        }

        initialLocalPos = transform.localPosition;
        mapInitialPos = mapTransform.localPosition;
    }

    void Update()
    {
        if (mapTransform != null)
        {
            Vector3 mapOffset = mapTransform.localPosition - mapInitialPos;
            transform.localPosition = initialLocalPos + mapOffset;
        }
    }
}
