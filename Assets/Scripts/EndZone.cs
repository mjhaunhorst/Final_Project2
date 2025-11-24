using UnityEngine;

public class EndZone : MonoBehaviour
{
    //hi guys
    private void OnTriggerEnter(Collider other)
    {
       if (other.CompareTag("Player"))
        {
            Debug.Log("You reached the end! Congratulations!");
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
}
