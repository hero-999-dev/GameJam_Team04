using UnityEngine;
using UnityEngine.InputSystem;

public class RoomDoor : MonoBehaviour
{

    [SerializeField] private Transform player;
    [SerializeField] private Collider2D clickArea;
    [SerializeField] private GameObject currentRoom;
    [SerializeField] private GameObject targetRoom;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject hoverVisual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        Mouse mouse = Mouse.current;
        Camera gamecamera = Camera.main;

        if (mouse == null || clickArea == null || gamecamera == null)
        {
            return;
        }

        Vector2 mousePosition = gamecamera.ScreenToWorldPoint(mouse.position.ReadValue());
        bool overDoor = clickArea.OverlapPoint(mousePosition);

        hoverVisual.SetActive(overDoor);

        if (mouse.leftButton.wasPressedThisFrame && overDoor)
        {
            SceneFader.Play(ChangeRoom);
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
