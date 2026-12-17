using UnityEngine;

public class Colider : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Human"))
        {
            other.tag = "Found";
            Debug.Log($"Human found! Changed tag to 'Found' on {other.name}");
            GlobalValues.totalHumansFound++;
        }
        
        else if (other.CompareTag("Robot"))
        {
            other.tag = "Found";
            Debug.Log($"Robot found! Changed tag to 'Found' on {other.name}");
            GlobalValues.totalRobotsFound++;
        }
    }
}
