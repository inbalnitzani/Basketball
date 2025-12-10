using UnityEngine;

public class JSpwaner: MonoBehaviour
{

    public GameObject prefabToSpawn;
    public int numberOfObjects = 100;
    public GameObject bob;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < numberOfObjects; i++)
        {
            Instantiate(prefabToSpawn);
            prefabToSpawn.GetComponent<Follower>().target = bob.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
