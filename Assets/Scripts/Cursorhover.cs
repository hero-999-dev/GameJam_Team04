using UnityEngine;
using UnityEngine.InputSystem;

public class Cursorhover : MonoBehaviour
{

    [SerializeField] private Texture2D normalCursor;
    [SerializeField] private Texture2D hoverCursor;
    [SerializeField] private LayerMask interactableLayer;


    private Texture2D currentCursor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Mouse mouse = Mouse.current;
        Camera gamecamera = Camera.main;

        if (mouse == null || gamecamera == null)
        {
            return;
        }

        Vector2 mousePosition = gamecamera.ScreenToWorldPoint(mouse.position.ReadValue());
        Collider2D box = Physics2D.OverlapPoint(mousePosition, interactableLayer);

        Texture2D nextCursor = normalCursor;
        Vector2 hotspot = new Vector2(2, 2);

        if (box != null)
        {
            nextCursor = hoverCursor;
            hotspot = new Vector2(5, 5);
        }

        if (nextCursor != currentCursor)
        {
            Cursor.SetCursor(nextCursor, hotspot, CursorMode.Auto);
            currentCursor = nextCursor;
        }
    }
}
