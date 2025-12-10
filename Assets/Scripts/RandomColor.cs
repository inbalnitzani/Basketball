using TMPro;
using UnityEngine;

public class RandomColor : MonoBehaviour
{
    public GameObject rightLed;
    public GameObject leftLed;
    public Material PinkLed;
    public Material BlueLed;
    public int changeInterval = 15; // seconds
    public TextMeshProUGUI countdownText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //initial color setup
        int randomColor = Random.Range(0, 2);
        if (randomColor == 0)
        {
            rightLed.GetComponent<Renderer>().material = PinkLed;
            leftLed.GetComponent<Renderer>().material = BlueLed;
        }
        else
        {
            rightLed.GetComponent<Renderer>().material = BlueLed;
            leftLed.GetComponent<Renderer>().material = PinkLed;
        }
    }

    // Update is called once per frame
    void Update()
    {

        //update countdown timer in last 5 seconds before color change
        int timeLeft = changeInterval - (Time.frameCount / 60) % changeInterval;
        if (timeLeft <= 5)
        {
            countdownText.text = timeLeft.ToString();
        }
        else
        {
            countdownText.text = "";
        }
        //every 2 seconds, change the color of the leds randomly between pink and blue
        if (rightLed != null)
        {
            if (Time.frameCount % (changeInterval * 60) == 0)
            {
                int randomColor = Random.Range(0, 2);
                if (randomColor == 0)
                {
                    rightLed.GetComponent<Renderer>().material = PinkLed;
                    leftLed.GetComponent<Renderer>().material = BlueLed;
                }
                else
                {
                    rightLed.GetComponent<Renderer>().material = BlueLed;
                    leftLed.GetComponent<Renderer>().material = PinkLed;
                }
            }

        }
    }

}
