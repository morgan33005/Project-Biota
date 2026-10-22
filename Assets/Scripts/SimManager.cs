using UnityEngine;
using TMPro; // Use if your button text is TextMeshPro

public class SimManager : MonoBehaviour
{
    private bool isStoped = false;

    private void Start(){
    }

    public void StartStop()
    {
        isStoped = !isStoped;

        if (isStoped)
        {
            Time.timeScale = 0f; // Freeze game time
        }
        else
        {
            Time.timeScale = 1f; // Resume normal game time
        }
    }

    
}
