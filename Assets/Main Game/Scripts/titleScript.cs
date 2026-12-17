using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class titleScript : MonoBehaviour
{
    bool cancelToggle = false;
    Vector3 startPosition = new Vector3(996.0f, 1200f, 0.0f);
    Vector3 targetPosition = new Vector3(996.0f, 805f, 0.0f);
    float progress = 0.0f;
    const float duration = 2.0f;

    void Start()
    {
        transform.position = startPosition;
    }

    void Update()
    {
        if (progress < 1.0f)
        {
            if (Input.GetMouseButtonDown(0))
            {
                cancelToggle = true;
            }
            if (!cancelToggle)
            {
                progress = Mathf.Clamp01(progress + Time.deltaTime / duration);
                transform.position = Vector3.Lerp(startPosition, targetPosition, progress);
            }
            else
            {
                transform.position = targetPosition;
                progress = 1.0f;
            }
        }

    }
}
