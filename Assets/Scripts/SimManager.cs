using UnityEngine;
using TMPro; 

public class SimManager : MonoBehaviour
{
    public string simName;
    
    void Start(){
        simName = WorldData.simName;
        Time.timeScale = 0f; // Freeze the simulation on start
    }

    public void Stop(){
        Time.timeScale = 0f; // Freeze simulation time
    }
    public void SetTime1(){
        Time.timeScale = 1f; // Set time speed to 1
    }
    public void SetTime2()
    {
        Time.timeScale = 2f; // Set time speed to 2
    }
    public void SetTime4()
    {
        Time.timeScale = 4f; // Set time speed to 4
    }
}
