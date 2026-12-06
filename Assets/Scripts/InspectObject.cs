using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InspectObject : MonoBehaviour
{

    [SerializeField] private Collider2D clickArea;
    [SerializeField] private GameObject messagePanel;
    [SerializeField] private TMP_Text text;
    [SerializeField] private string message;
    [SerializeField] private string secondMessage;
    [SerializeField] private string thirdMessage;
    [SerializeField] private string fourthMessage;
    [SerializeField] private string fifthMessage;
    [SerializeField] private string sixt;
    [SerializeField] private string sevent;
    [SerializeField] private string eightt;
    [SerializeField] private string ninet;
    [SerializeField] private string tent;

    [SerializeField] private UnityEvent onInspect = new UnityEvent();

    [SerializeField] private UnityEvent afterDialogue = new UnityEvent();
    [SerializeField] private bool fadeAfterDialogue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (messagePanel != null && messagePanel.activeInHierarchy)
        {
            return;
        }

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
                DialogueBox dialogueBox = messagePanel.GetComponent<DialogueBox>();
                dialogueBox.extraMessages(secondMessage, thirdMessage, fourthMessage, fifthMessage, sixt, sevent, eightt, ninet, tent);
                dialogueBox.SetAfterDialogue(afterDialogue, fadeAfterDialogue);

                text.text = message;
                messagePanel.SetActive(true);
                onInspect.Invoke();
            }
        }

    }
}
