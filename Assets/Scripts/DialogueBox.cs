using TMPro;
using UnityEngine;

public class DialogueBox : MonoBehaviour
{

    [SerializeField] private TMP_Text text;

    //maid part
    [SerializeField] private GameObject introMaid;
    [SerializeField] private GameObject afterMaid;


    private float elapse;

    private string secondMessage;
    private string thirdMessage;

    public void extraMessages(string second, string third)
    {
        secondMessage = second;
        thirdMessage = third;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        elapse = elapse + Time.deltaTime;
        text.maxVisibleCharacters = (int)(elapse * 20f);
    }

    private void OnEnable()
    {
        elapse = 0f;
        text.maxVisibleCharacters = 0;
    }

    public void Close()
    {
        if (text.maxVisibleCharacters < text.text.Length)
        {
            return;
        }

        if (!string.IsNullOrEmpty(secondMessage))
        {
            text.text = secondMessage;
            secondMessage = "";
        }
        else if (!string.IsNullOrEmpty(thirdMessage))
        {
            text.text = thirdMessage;
            thirdMessage = "";
        }
        else
        {
            gameObject.SetActive(false);

            if (introMaid != null && afterMaid != null && introMaid.activeInHierarchy)
            {
                introMaid.GetComponent<BoxCollider2D>().enabled = false;
                SceneFader.Play(RemoveMaid);
            }

            return;
        }

        elapse = 0f;
        text.maxVisibleCharacters = 0;
    }

    //removing maind
    private void RemoveMaid()
    {
        introMaid.SetActive(false);
        afterMaid.SetActive(true);
    }
}
