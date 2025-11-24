using UnityEngine;

public class ObstacleScore : MonoBehaviour
{

    public static int score = 0;
    private bool scored = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!scored && other.CompareTag("Player")) 
        {
            score++;
            scored = true;
            Destroy(gameObject);
            Debug.Log("Score; " + score);


        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
