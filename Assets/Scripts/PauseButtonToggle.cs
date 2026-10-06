using UnityEngine;
using TMPro; // Use if your button text is TextMeshPro

public class PauseButtonToggle : MonoBehaviour
{
    private bool isPaused = false;
    public GameObject pauseMenuUI; // Optional: drag your pause panel here
    // public TextMeshProUGUI buttonText; // Optional: to change button text to "Pause"/"Resume"

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f; // Freeze game time
            if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
            // if (buttonText != null) buttonText.text = "Resume";
        }
        else
        {
            Time.timeScale = 1f; // Resume normal game time
            if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
            // if (buttonText != null) buttonText.text = "Pause";
        }
    }
}
