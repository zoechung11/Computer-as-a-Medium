using UnityEngine;

public class Trap : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public GameObject EvilCookie;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            playerHealth.health -= 10;
        }
        if(other.CompareTag("Player"))
        {
            EvilCookie.SetActive(true);
        }
        else
        {
            EvilCookie.SetActive(false);
        }
    }
}
