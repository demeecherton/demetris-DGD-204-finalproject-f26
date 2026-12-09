using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
public class GameManager : MonoBehaviour
{
    //Variables
    public TextMeshProUGUI text;
    public GameObject projectile;

    public GameObject Triangle;

    public InputActionReference shoot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
}
