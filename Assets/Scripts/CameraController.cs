using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraController : MonoBehaviour
{
    public Transform bob;
    public Vector3 offset = new Vector3(10, 1, 0);

    public float distanceBack = 7f; 
    public float heightUp = 7f;    

    public float lookOffset = 1.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (bob == null) return;

        Vector3 targetPosition = bob.position - (bob.forward * distanceBack) + (Vector3.up * heightUp);

        transform.position = targetPosition;

        transform.LookAt(bob.position + Vector3.up * lookOffset);

    }
}
