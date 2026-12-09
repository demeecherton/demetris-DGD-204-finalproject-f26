using UnityEngine;
using UnityEngine.InputSystem;

public class WASD_NewInputSystem : MonoBehaviour
{
    //Variables
    public float speed;

    private Vector3 position;

    public InputActionReference movement;

    public GameManager gm;

    private SpriteRenderer color;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //read the value of our movement to find the position we are in
        position = movement.action.ReadValue<Vector2>() * speed * Time.deltaTime;

        //tell the triangle to move
        transform.position += position;
    }
}
