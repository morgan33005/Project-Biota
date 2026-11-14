using UnityEngine;
using System.IO;

[System.Serializable]
public class saveData{
    public int[] pElevations;
    public char[] pTerrains;
    public int wWidth;
}

public class SaveButtonLogic : MonoBehaviour{
    public Transform world;
    public Transform simManager;

    public void save(){
        int[] pixelElevations = new int[world.childCount];
        char[] pixelTerrains = new char[world.childCount];
        int worldWidth = world.GetComponent<WorldGen>().WorldWidth;
        
        //recreate the "pixelElevations", and "pixelTerrains" strings from objects in the heirarchy
        int i = 0;
        foreach(Transform child in world){
            pixelElevations[i] = (int)(child.localPosition.z);
            pixelTerrains[i] = child.name.Contains("Water") ? 'W' : 'G';
            i++;
        }

        saveData data = new saveData();
        data.pElevations = pixelElevations;
        data.pTerrains = pixelTerrains;
        data.wWidth = worldWidth;

        string dataJson = JsonUtility.ToJson(data, true);
        string path = Path.Combine(Application.persistentDataPath, $"{simManager.GetComponent<SimManager>().simName}.json");
        File.WriteAllText(path, dataJson);
        Debug.Log($"Saved to: {path}");
    }
}
