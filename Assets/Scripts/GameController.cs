using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public int pinkScore;
    public int blueScore;
    public TextMeshProUGUI pinkText;
    public TextMeshProUGUI blueText;

    void Awake()
    {
        // Ensure only one instance of GameController exists
        if (Instance == null)
        {
            Instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddPinkScore()
    {
        pinkScore++;
        pinkText.text = pinkScore.ToString();
    }

    public void AddBlueScore()
    {
        blueScore++;
        blueText.text = blueScore.ToString();
    }

    public void SubtractPinkScore()
    {
        pinkScore--;
        pinkText.text = pinkScore.ToString();
    }

    public void SubtractBlueScore()
    {
        blueScore--;
        blueText.text = blueScore.ToString();
    }

}
