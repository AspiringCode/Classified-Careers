using JetBrains.Annotations;
using UnityEngine;

public class SpawnNew : MonoBehaviour
{
    public GameObject cubePrefab;
    public int PERSON;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < PERSON; i++)
        {
            Vector3 randomSpawnPosition = new Vector3(Random.Range(-85, 806), 0, Random.Range(130, 1075));
            GameObject newCube = Instantiate(cubePrefab, randomSpawnPosition, Quaternion.identity);
            while (CheckForCollisions())
            {
                Destroy(newCube);
                randomSpawnPosition = new Vector3(Random.Range(-85, 806), 0, Random.Range(130, 1075));
                newCube = Instantiate(cubePrefab, randomSpawnPosition, Quaternion.identity);
            }
            newCube.transform.localScale = new Vector3(2, 2, 2);
            newCube.transform.Rotate(0, Random.Range(0,360), 0, Space.Self);
            Debug.Log(newCube.tag);
        }
    }

    bool CheckForCollisions()
    {
        float radius = 5.0f;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Building"))
            {
                return true;
            }
        }
        return false;
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
