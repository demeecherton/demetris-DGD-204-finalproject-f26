using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
public class GameManager : MonoBehaviour
{
    //Variables
    public TextMeshProUGUI text;
    public GameObject projectile;
    public GameObject Triangle;
    public GameObject Enemy;

    public InputActionReference shoot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Respawn();
    }

    // Update is called once per frame
    void Update()
    {
        if (shoot.action.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    //make a function that shoots projectiles
    public void Shoot()
    {
        //shoot a projectile from the player location
     GameObject bullet =   Instantiate(projectile, Triangle.transform.position, Triangle.transform.rotation);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 1) * 16;
    }

    //make a function that randomly spawns enemies
    public void Respawn()
    {
        //spawn an enemy at a random x location but in the same y location
        Instantiate(Enemy, new Vector2(Random.Range(-6f, 6f), Enemy.transform.position.y), Enemy.transform.rotation);
    }
}
