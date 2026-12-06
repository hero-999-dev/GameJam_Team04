using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class HallwayExit : MonoBehaviour
{

    [SerializeField] private Transform player;
    [SerializeField] private GameObject exitVisual;
    [SerializeField] private float showDistance = 2f;
    [SerializeField] private Collider2D clickArea;


    [SerializeField] private GameObject currentRoom;
    [SerializeField] private GameObject targetRoom;
    [SerializeField] private Transform spawnPoint;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (player == null || exitVisual == null)
        {
            return;
        }


        // To show arrow (or whatever it will be) for exiting room 
        float distance = player.position.x - transform.position.x;
        distance = Mathf.Abs(distance);

        if (distance < showDistance)
        {
            exitVisual.SetActive(true);
            CheckClick();
        }
        else
        {
            exitVisual.SetActive(false);
        }


    }

    // Checking click for changing room
    private void CheckClick()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null || clickArea == null)
        {
            return;
        }
            
        if (mouse.leftButton.wasPressedThisFrame)
        {
            Camera gamecamera = Camera.main;

            if (gamecamera == null)
            {
                return;
            }


            Vector2 clickPosition = gamecamera.ScreenToWorldPoint(mouse.position.ReadValue());

            if(clickArea.OverlapPoint(clickPosition) == true)
            {
                SceneFader.Play(ChangeRoom);
            }


        }
    
    }


    // Changing room
    private void ChangeRoom()
    {
        if (currentRoom == null || targetRoom == null || spawnPoint == null)
        {
            return;
        }

        player.position = spawnPoint.position;
        targetRoom.SetActive(true);
        currentRoom.SetActive(false);
    }

}
