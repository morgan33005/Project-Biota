using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class WorldGen : MonoBehaviour
{
    public GameObject   groundE0Prefab,  //prefab references for world spawn
                        groundE1Prefab, 
                        groundE2Prefab, 
                        groundE3Prefab, 
                        groundE4Prefab, 
                        groundE5Prefab, 
                        groundE6Prefab, 
                        groundE7Prefab, 
                        groundE8Prefab, 
                        groundE9Prefab, 
                        groundE10Prefab, 
                        groundE11Prefab, 
                        groundE12Prefab, 
                        groundE13Prefab, 
                        groundE14Prefab, 
                        groundE15Prefab, 
                        groundE16Prefab, 
                        groundE17Prefab, 
                        groundE18Prefab, 
                        groundE19Prefab,
                        waterPrefab;
    public Transform parentContainer; //reference for where world tiles are instantiated into

    private int[] pixelElevations = new int[0]; //global initializations for the arrays holding pixel data
    private char[] pixelTerrains = new char[0];
    private int worldWidth;
    public int WorldWidth => worldWidth; //This is exposing the value of worldWidth so other functions can see it but not change it
    
    void Start()
    {
        pixelElevations = WorldData.pixelElevations;
        pixelTerrains = WorldData.pixelTerrains;
        worldWidth = WorldData.worldWidth;
        
        SpawnWorld();
    } 

    public void SpawnWorld(){
        int worldHeight = pixelElevations.Length/worldWidth;
        Debug.Log($"world width: {worldWidth}");
        Debug.Log($"world height: {worldHeight}");
        for(int i=0; i < worldHeight; i++){
            for(int j=0; j < worldWidth; j++){
                int elevation = pixelElevations[i * worldWidth +j];
                Vector3 spawnPos = new Vector3(j, i, elevation);
                char terrain = pixelTerrains[i * worldWidth + j];
                
                if(terrain == 'G'){
                    switch(elevation){
                        case 0:
                            Instantiate(groundE0Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 1:
                            Instantiate(groundE1Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 2:
                            Instantiate(groundE2Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 3:
                            Instantiate(groundE3Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 4:
                            Instantiate(groundE4Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 5:
                            Instantiate(groundE5Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 6:
                            Instantiate(groundE6Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 7:
                            Instantiate(groundE7Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 8:
                            Instantiate(groundE8Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 9:
                            Instantiate(groundE9Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 10:
                            Instantiate(groundE10Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 11:
                            Instantiate(groundE11Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 12:
                            Instantiate(groundE12Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 13:
                            Instantiate(groundE13Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 14:
                            Instantiate(groundE14Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 15:
                            Instantiate(groundE15Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 16:
                            Instantiate(groundE16Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 17:
                            Instantiate(groundE17Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 18:
                            Instantiate(groundE18Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                        case 19:
                            Instantiate(groundE19Prefab, spawnPos, Quaternion.identity, parentContainer);
                            break;
                    }
                } else if(terrain == 'W'){
                    Instantiate(waterPrefab, spawnPos, Quaternion.identity, parentContainer);
                }
            }
        }
    }
}
