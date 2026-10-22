using UnityEngine;
using System.IO;

public class WorldGen : MonoBehaviour
{
    private string world =  "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGWWGGGGGGGGGG" +
                            "GGGGGGGWWWWGGGGGGGGG" +
                            "GGGGGGWWWWWWGGGGGGGG" +
                            "GGGGGWWWWWWWWGGGGGGG" +
                            "GGGGGWWWWWWWWGGGGGGG" +
                            "GGGGGGWWWWWWGGGGGGGG" +
                            "GGGGGGGWWWWGGGGGGGGG" +
                            "GGGGGGGGWWGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG" +
                            "GGGGGGGGGGGGGGGGGGGG";
    public int worldWidth;
    public GameObject groundPrefab;
    public GameObject waterPrefab;
    public Transform parentContainer;
    
    void Start()
    {
        SpawnWorld();
    }

    public void SpawnWorld(){
        int worldHeight = world.Length/worldWidth;

        for(int i=0; i < worldHeight; i++){
            for(int j=0; j < worldWidth; j++){
                Vector3 spawnPos = new Vector3(j, -i, 0);
                
                char tile = world[i * worldWidth + j];
                
                if(tile == 'G'){
                    Instantiate(groundPrefab, spawnPos, Quaternion.identity, parentContainer);
                } else if(tile == 'W'){
                    Instantiate(waterPrefab, spawnPos, Quaternion.identity, parentContainer);
                }
            }
        }
    }
}
