using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        renderer.material.color = Color.grey;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
