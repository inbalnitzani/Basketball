using TMPro;
using UnityEngine;

public class ScoreCount : MonoBehaviour
{
    public GameObject led;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter(Collider other)
    {
        string ledColor = led.GetComponent<Renderer>().sharedMaterial.name;
        if(other.gameObject.CompareTag("pink"))
        {
            if (ledColor == "PinkLed")
            {
                Debug.Log("HITTTTT PINK");
                GameController.Instance.AddPinkScore();
            }

            else
            {
                Debug.Log("MISS PINK");
                GameController.Instance.SubtractPinkScore();
            }
        }
        else if(other.gameObject.CompareTag("blue"))
        {
            if(ledColor == "BlueLed")
                GameController.Instance.AddBlueScore();
            else
                GameController.Instance.SubtractBlueScore();
        }
    }
}
