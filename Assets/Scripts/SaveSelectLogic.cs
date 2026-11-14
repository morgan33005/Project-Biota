using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class SaveSelectLogic : MonoBehaviour
{
    public string Dst = "";
    public string saveName = "";

    public void ReadSaveFile(){
        if(Dst == "Simulation Creation Screen"){
            SceneManager.LoadScene(Dst);
        } else{
            string path = Path.Combine(
                Application.persistentDataPath,
                $"{saveName}.json"
            );

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);

                saveData data = JsonUtility.FromJson<saveData>(json);

                // Transfer loaded data to WorldData (Class structure for WorldData is in SaveButtonLogic)
                WorldData.simName = saveName;
                WorldData.pixelElevations = data.pElevations;
                WorldData.pixelTerrains = data.pTerrains;
                WorldData.worldWidth = data.wWidth;

                SceneManager.LoadScene(Dst);
            }
            else
            {
                Debug.LogError($"Save file not found: {path}");
            }
        }        
    }
}
