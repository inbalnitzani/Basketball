using UnityEngine;

public class BobController : MonoBehaviour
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

        if (Input.GetKey(KeyCode.UpArrow)) moveInput = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) moveInput = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) turnInput = 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) turnInput = -1f;

        //float xDir = Input.GetAxis("Horizontal");
        //float yDir = Input.GetAxis("Vertical");

        //transform.Rotate(transform.up, xDir * rotationSpeed * Time.deltaTime);
        //transform.Translate(Vector3.forward * yDir * speed * Time.deltaTime);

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
