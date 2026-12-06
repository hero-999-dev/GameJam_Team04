using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class DialogueBox : MonoBehaviour
{

    [SerializeField] private TMP_Text text;

    //maid part
    [SerializeField] private GameObject introMaid;
    [SerializeField] private GameObject afterMaid;


    private float elapse;

    private string secondMessage;
    private string thirdMessage;

    private string fourthMessage;

    private string fifthMessage;
    private string sixt;
    private string sevent;
    private string eightt;
    private string ninet;
    private string tent;

    private UnityEvent finishAction;
    private bool fadeOnFinish;

    public void SetAfterDialogue(UnityEvent action, bool fade)
    {
        finishAction = action;
        fadeOnFinish = fade;
    }

    public void extraMessages(string second, string third, string fourth, string fifth, string six, string seven, string eight, string nine, string ten)
    {
        secondMessage = second;
        thirdMessage = third;
        fourthMessage = fourth;
        fifthMessage = fifth;
        sixt = six;
        sevent = seven;
        eightt = eight;
        ninet = nine;
        tent = ten;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        elapse = elapse + Time.deltaTime;
        text.maxVisibleCharacters = (int)(elapse * 50f);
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
        else if (!string.IsNullOrEmpty(fourthMessage))
        {
            text.text = fourthMessage;
            fourthMessage = "";
        }
        else if (!string.IsNullOrEmpty(fifthMessage))
        {
            text.text = fifthMessage;
            fifthMessage = "";
        }
        else if (!string.IsNullOrEmpty(sixt))
        {
            text.text = sixt;
            sixt = "";
        }
        else if (!string.IsNullOrEmpty(sevent))
        {
            text.text = sevent;
            sevent = "";
        }
        else if (!string.IsNullOrEmpty(eightt))
        {
            text.text = eightt;
            eightt = "";
        }
        else if (!string.IsNullOrEmpty(ninet))
        {
            text.text = ninet;
            ninet = "";
        }
        else if (!string.IsNullOrEmpty(tent))
        {
            text.text = tent;
            tent = "";
        }
        else
        {
            gameObject.SetActive(false);

            if (introMaid != null && afterMaid != null && introMaid.activeInHierarchy)
            {
                introMaid.GetComponent<BoxCollider2D>().enabled = false;
                SceneFader.Play(RemoveMaid);
            }

            if (finishAction != null)
            {
                if (fadeOnFinish)
                {
                    SceneFader.Play(finishAction.Invoke);
                }
                else
                {
                    finishAction.Invoke();
                }

                finishAction = null;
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
