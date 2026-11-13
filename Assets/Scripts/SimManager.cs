using UnityEngine;
using TMPro; // Use if your button text is TextMeshPro

public class SimManager : MonoBehaviour
{
    private bool isStoped = false;

    private void Start(){
    }

    public void Stop(){
        isStoped = true;
        Time.timeScale = 0f; // Freeze game time
    }
    public void SetTime1(){
        isStoped = false;
        Time.timeScale = 1f; // Set time speed to 1
    }
    public void SetTime2()
    {
        isStoped = false;
        Time.timeScale = 2f; // Set time speed to 2
    }
    public void SetTime4()
    {
        isStoped = false;
        Time.timeScale = 4f; // Set time speed to 4
    }


}
