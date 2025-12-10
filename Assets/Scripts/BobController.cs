using UnityEngine;

public class BobMovment : MonoBehaviour
{

    public float speed = 5;
    public float rotationSpeed = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        float xDir = Input.GetAxis("Horizontal");
        float yDir = Input.GetAxis("Vertical");

        transform.Rotate(transform.up, xDir * rotationSpeed * Time.deltaTime);
        transform.Translate(Vector3.forward * yDir * speed * Time.deltaTime);

    }
}
