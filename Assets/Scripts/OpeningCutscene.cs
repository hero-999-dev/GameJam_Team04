using System.Collections;
using UnityEngine;

public class OpeningCutscene : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(5f);
        GetComponent<Canvas>().sortingOrder = 0;
        SceneFader.Load("MovementTest");
    }
}
