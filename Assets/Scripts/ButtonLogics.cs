using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonLogics : MonoBehaviour
{
    public string Dst = "";
    public void MoveScene(){
        
        SceneManager.LoadScene(Dst);
    }
    public void quit(){
        Application.Quit();
        Debug.Log("Quit");
    }
}
