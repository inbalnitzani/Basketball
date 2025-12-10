using UnityEngine;

public class ballDestroyer : MonoBehaviour
{

    public float secToLive = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, secToLive);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
