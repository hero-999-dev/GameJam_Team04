using UnityEngine;
using UnityEngine.InputSystem;

public class Notebook : MonoBehaviour
{
    [SerializeField] private GameObject notebookInspect;
    [SerializeField] private GameObject NotebookImage;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject bedromExit;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (notebookInspect == null || NotebookImage == null || notebookInspect.activeSelf)
        {
            return;
        }

        if (dialoguePanel != null && dialoguePanel.activeInHierarchy)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
        {
            NotebookImage.SetActive(!NotebookImage.activeSelf);
        }

    }
}
