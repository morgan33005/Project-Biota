using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class WorldGen : MonoBehaviour{
    [Header("World Spawn Visuals")]
    public GameObject groundPrefab;  //prefab references for world spawn
    public GameObject waterPrefab;
    public Transform parentContainer; //reference for where world tiles are instantiated into

    [Header("Environment Root")]
    public EnvironmentBlock rootBlock;

    [Header("Environment Data")]
    public double temperature;
    public double humidity;
    public double precipitation;
    public Vector2 wind;

    private readonly (int elevation, Color32 color)[] groundPalette =
    {
        (0,  new Color32(229, 224, 208, 255)),
        (1,  new Color32(185, 181, 167, 255)),
        (2,  new Color32(203, 190, 170, 255)),
        (3,  new Color32(220, 203, 170, 255)),
        (4,  new Color32(233, 217, 181, 255)),
        (5,  new Color32(241, 221, 169, 255)),
        (6,  new Color32(238, 212, 150, 255)),
        (7,  new Color32(233, 203, 128, 255)),
        (8,  new Color32(228, 193, 110, 255)),
        (9,  new Color32(221, 180, 94, 255)),
        (10, new Color32(212, 166, 83, 255)),
        (11, new Color32(204, 153, 77, 255)),
        (12, new Color32(194, 139, 72, 255)),
        (13, new Color32(183, 126, 67, 255)),
        (14, new Color32(170, 112, 64, 255)),
        (15, new Color32(155, 99, 58, 255)),
        (16, new Color32(137, 86, 55, 255)),
        (17, new Color32(117, 74, 48, 255)),
        (18, new Color32(96, 64, 45, 255)),
        (19, new Color32(73, 53, 42, 255))
    };

    private int[] pixelElevations = new int[0]; //global initializations for the arrays holding pixel data
    private char[] pixelTerrains = new char[0];
    private int worldWidth;
    public int WorldWidth => worldWidth; //This is exposing the value of worldWidth so other functions can see it but not change it
    
    public void SpawnWorld(){
        int worldHeight = pixelElevations.Length/worldWidth;
        Debug.Log($"world width: {worldWidth}");
        Debug.Log($"world height: {worldHeight}");
        for(int i=0; i < worldHeight; i++){
            for(int j=0; j < worldWidth; j++){
                int elevation = pixelElevations[i * worldWidth + j];
                Vector3 spawnPos = new Vector3(j, i, elevation);
                char terrain = pixelTerrains[i * worldWidth + j];
                
                if(terrain == 'G'){
                    GameObject pixel = Instantiate(groundPrefab, spawnPos, Quaternion.identity, parentContainer);
                    //set spawned pixels color
                    Renderer rend = pixel.GetComponent<Renderer>();
                    Color32 color = groundPalette[elevation].color;
                    rend.material.color = color;
                } else if(terrain == 'W'){
                    Instantiate(waterPrefab, spawnPos, Quaternion.identity, parentContainer);
                }
            }
        }
    }

    private void CreateEnvironment(){
        rootBlock = new EnvironmentBlock(); //create the root of the environment
        rootBlock.layer = 0;
        rootBlock.width = worldWidth;
        rootBlock.height = pixelElevations.Length/worldWidth;
        rootBlock.x = 0;
        rootBlock.y = 0;
        rootBlock.worldVariables = new WorldVariables();

        rootBlock.worldVariables.temperature = temperature;
        rootBlock.worldVariables.humidity = humidity;
        rootBlock.worldVariables.precipitation = precipitation;
        rootBlock.worldVariables.wind = wind;
        
        SubdivideRegion(rootBlock, 5); //split the world into its regions
        foreach (var child in rootBlock.children){ //split the regions further
            SubdivideRegion(child, 5);
        }
    }

    private void SubdivideRegion(EnvironmentBlock parent, int divisions){
        double childWidth = parent.width / divisions;
        double childHeight = parent.height / divisions;

        for (int y = 0; y < divisions; y++)
        {
            for (int x = 0; x < divisions; x++)
            {
                EnvironmentBlock child = new EnvironmentBlock();

                child.layer = parent.layer + 1;

                child.x = parent.x + (x * childWidth);
                child.y = parent.y + (y * childHeight);

                child.width = childWidth;
                child.height = childHeight;

                parent.children.Add(child);
            }
        }
    }
    
    void Start()
    {
        pixelElevations = WorldData.pixelElevations;
        pixelTerrains = WorldData.pixelTerrains;
        worldWidth = WorldData.worldWidth;
        
        SpawnWorld();
        CreateEnvironment();
    }   
}
