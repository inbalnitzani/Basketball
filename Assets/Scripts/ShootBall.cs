using UnityEngine;

public class ShootBall : MonoBehaviour
{

    public GameObject ballPrefab;
    public float throwForwardForce;
    public float throwUpForce;
    public Transform ballPoz;
    public KeyCode shootKey;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyUp(shootKey))
        {
            GameObject ball = Instantiate(ballPrefab,ballPoz.position,ballPoz.rotation);
            ball.GetComponent<Rigidbody>().AddForce(ballPoz.forward * throwForwardForce, ForceMode.Impulse);
            ball.GetComponent<Rigidbody>().AddForce(ballPoz.up * throwUpForce, ForceMode.Impulse);

            if (gameObject.name == "PinkBob")
                ball.tag = "pink";
            else if (gameObject.name == "BlueBob")
                ball.tag = "blue";
        }
        
    }
}
