using UnityEngine;

public class RandomPostion : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public float size = 10f;

    void Start()
    {
        transform.position = new Vector3(
            Random.Range(-size, size),
            0,
            Random.Range(-size, size)
        );
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
