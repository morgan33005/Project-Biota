using UnityEngine;

public class SaveSimulation : MonoBehaviour
{
    public Transform world;

    public void save(){
        int[] pixelElevations = new int[world.childCount];
        char[] pixelTerrains = new char[world.childCount];
        int worldWidth = world.GetComponent<WorldGen>().WorldWidth;
        
        //recreate the "pixelElevations", and "pixelTerrains" strings
        int i = 0;
        foreach(Transform child in world){
            pixelElevations[i] = (int)(child.localPosition.z);
            pixelTerrains[i] = child.name.Contains("Water") ? 'W' : 'G';
            i++;
        }
    }
}
