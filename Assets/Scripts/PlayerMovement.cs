using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private float speed = 2f;
    [SerializeField] private float leftLimit = -10f;
    [SerializeField] private float rightLimit = 10f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }



    // Update is called once per frame
    void Update()
    {
        //Movement
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return;            
        }

        int direction = 0;

        if (keyboard.aKey.isPressed)
        {
            direction = direction -1;
        }

        if (keyboard.dKey.isPressed)
        {
            direction = direction + 1;
        }

        Vector3 position = transform.position;
        position.x = position.x + direction * speed * Time.deltaTime;

        // Left and right limits
        if (position.x < leftLimit)
        {
            position.x = leftLimit;
        }
        if (position.x > rightLimit)
        {
            position.x = rightLimit;
        }

        transform.position = position;


       

    }
}
