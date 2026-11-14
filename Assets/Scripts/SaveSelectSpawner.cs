using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Linq;

public class SaveSelectSpawner : MonoBehaviour
{
    public GameObject buttonPrefab;
    public Transform buttonParent;
    private string[] saveFiles = new string[0];

    void Start()
    {
        WorldData.Reset();
        saveFiles = Directory.GetFiles(Application.persistentDataPath, "*.json");
        SpawnButtons();
    }

    void SpawnButtons(){
        foreach (string file in saveFiles)
        {
            string saveName = Path.GetFileNameWithoutExtension(file);
            makeButton($"{saveName}", "Simulation");
        }
        makeButton("+ Create New", "Simulation Creation Screen");
    }

    void makeButton(string fileName, string Destination){
        GameObject newButton = Instantiate(buttonPrefab, buttonParent);

        // 2. Set the text component (if using legacy UI.Text or TextMeshPro)
        TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
        if (buttonText != null)
        {
            buttonText.text = fileName;
        }

        // Attach ButtonLogics if it isn't already attached
        SaveSelectLogic logic = newButton.GetComponent<SaveSelectLogic>();
        if (logic == null)
        {
            logic = newButton.AddComponent<SaveSelectLogic>();
        }

        // Set the destination scene
        logic.Dst = Destination;
        
        if(Destination != "Simulation Creation Screen"){
            logic.saveName = fileName;
        }

        // Connect the button's click event
        Button button = newButton.GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(logic.ReadSaveFile);
        }
    }

}
