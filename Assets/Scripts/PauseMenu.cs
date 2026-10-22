using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public GameObject container;
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame){
            container.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void ResumeButton(){
        container.SetActive(false);
            Time.timeScale = 1f;
    }
}
