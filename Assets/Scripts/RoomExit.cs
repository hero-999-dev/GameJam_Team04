using UnityEngine;

public class RoomExit : MonoBehaviour
{

    [SerializeField] private Transform player;
    [SerializeField] private GameObject exitVisual;
    [SerializeField] private float showDistance = 2f;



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
        }
        else
        {
            exitVisual.SetActive(false);
        }

    }
}
