using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InspectObject : MonoBehaviour
{

    [SerializeField] private Collider2D clickArea;
    [SerializeField] private GameObject messagePanel;
    [SerializeField] private TMP_Text text;
    [SerializeField] private string message;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Mouse mouse = Mouse.current;

        if(mouse == null || clickArea == null)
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

            Vector2 mousePosition = gamecamera.ScreenToWorldPoint(mouse.position.ReadValue());

            if (clickArea.OverlapPoint(mousePosition) == true)
            {
                text.text = message;
                messagePanel.SetActive(true);
            }
        }

    }
}
