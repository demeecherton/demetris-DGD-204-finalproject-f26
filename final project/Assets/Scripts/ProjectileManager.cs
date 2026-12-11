using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    //Variables
    public GameManager gm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //destroy the enemy on trigger enter//
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //destroy whatever it runs into
        Destroy(collision.gameObject);

        //recreate the object i just destroyed
        gm.Respawn();
    }
}
