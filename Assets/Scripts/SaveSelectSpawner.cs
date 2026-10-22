using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SaveSelectSpawner : MonoBehaviour
{
    public GameObject buttonPrefab;
    public Transform buttonParent;
    public int numberOfButtons = 5;

    void Start()
    {
        SpawnButtons();
    }

    void SpawnButtons(){
        for(int i = 0; i < numberOfButtons; i++){
            makeButton($"Sim {i + 1}");
        }
        makeButton("+ Create New");
    }

    void makeButton(string varText){
        GameObject newButton = Instantiate(buttonPrefab, buttonParent);

        // 2. Set the text component (if using legacy UI.Text or TextMeshPro)
        TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.text = varText;
        }

        // Attach ButtonLogics if it isn't already attached
        ButtonLogics logic = newButton.GetComponent<ButtonLogics>();

        if (logic == null)
        {
            logic = newButton.AddComponent<ButtonLogics>();
        }

        // Set the destination scene
        if (varText == "+ Create New")
        {
            logic.Dst = "Simulation Creation Screen";
        }
        else
        {
            logic.Dst = "Simulation";
        }

        // Connect the button's click event
        Button button = newButton.GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(logic.MoveScene);
        }
    }

}
