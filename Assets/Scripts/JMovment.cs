using UnityEngine;

public class JMovment : MonoBehaviour
{

    public float speed = 2f;
    public float rotationSpeed = 200f;
    private float moveInput;
    private float turnInput;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {

        moveInput = 0f;
        turnInput = 0f;

        if (Input.GetKey(KeyCode.W)) moveInput = 1f;
        if (Input.GetKey(KeyCode.S)) moveInput = -1f;
        if (Input.GetKey(KeyCode.D)) turnInput = 1f;
        if (Input.GetKey(KeyCode.A)) turnInput = -1f;

    }

    private void FixedUpdate()
    {
        Turn();
        Move();
    }

    void Move()
    {
        Vector3 moveDirection = transform.forward * moveInput;
        Vector3 desiredVelocity = moveDirection * speed;
        rb.linearVelocity = new Vector3(desiredVelocity.x, rb.linearVelocity.y, desiredVelocity.z);
    }

    void Turn()
    {
        float turnAmount = turnInput * rotationSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }
}
