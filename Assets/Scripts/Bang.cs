using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bang : MonoBehaviour
{

    float timer = 100f;
    bool stop = false;
    bool hasBanged = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hasBanged)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            stop = !stop;
        }

        if (!stop)
        {
            timer -= Time.deltaTime;
            int seconds = Mathf.FloorToInt(timer);

            if (seconds > 0)
            {
                Debug.Log(seconds);
            }
            else
            {
                Debug.Log("Bang!");
                hasBanged = true;
            }
        }




    }
}
