using UnityEngine;
using System.Collections.Generic;

public class WorldGen : MonoBehaviour{
    [Header("World Spawn Visuals")]
    public bool mergeTilesAfterSpawn = true;
    private readonly List<GameObject> spawnedTiles = new List<GameObject>();
    public GameObject groundPrefab;     // prefab references for ground pixels ('G')
    public GameObject waterPrefab;      // prefab references for water pixels ('W')
    public Transform parentContainer;   // parent object that all instantiated tiles are placed under

    [Header("Environment Root")]
    public EnvironmentBlock rootBlock;  // top to the environment tree

    [Header("Environment Data")]
    public float temperature;
    public float humidity;
    public float precipitation;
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

    private int[] pixelElevations = new int[0]; // elevation of each tile
    private char[] pixelTerrains = new char[0]; // terrain type of each pixel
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
                
                if (terrain == 'G')
            {
                GameObject tile = Instantiate(groundPrefab, spawnPos, Quaternion.identity, parentContainer);
                int paletteIndex = Mathf.Clamp(elevation, 0, groundPalette.Length - 1);
                tile.GetComponent<Renderer>().material.color = groundPalette[paletteIndex].color;
                spawnedTiles.Add(tile);
            }
            else if (terrain == 'W')
            {
                spawnedTiles.Add(Instantiate(waterPrefab, spawnPos, Quaternion.identity, parentContainer));
            }
            }
        }
    }

[Header("Single Texture Mode")]
public bool useSingleTexture = true;
public Color32 waterColor = new Color32(64, 120, 200, 255);   // set this to match your water prefab

private void SpawnWorldTexture()
{
    int width = worldWidth;
    int height = pixelElevations.Length/worldWidth;

    // one pixel in the texture = one tile
    Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
    texture.filterMode = FilterMode.Point;       // keep pixels sharp, no blurring
    texture.wrapMode = TextureWrapMode.Clamp;

    Color32[] pixels = new Color32[width * height];
    for (int i = 0; i < pixels.Length; i++)
    {
        char terrain = pixelTerrains[i];
        if (terrain == 'G')
        {
            int paletteIndex = Mathf.Clamp(pixelElevations[i], 0, groundPalette.Length - 1);
            pixels[i] = groundPalette[paletteIndex].color;
        }
        else if (terrain == 'W')
        {
            pixels[i] = waterColor;
        }
        else
        {
            pixels[i] = new Color32(0, 0, 0, 0);     // unknown terrain stays transparent
        }
    }
    texture.SetPixels32(pixels);
    texture.Apply();

    // 1 pixel per unit, so the map keeps the same size as the old tiles
    Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.zero, 1f, 0, SpriteMeshType.FullRect);

    GameObject map = new GameObject("World Map");
    map.transform.SetParent(parentContainer);
    map.transform.position = new Vector3(-0.5f, -0.5f, 0f);   // old tiles were centered on whole numbers
    SpriteRenderer renderer = map.AddComponent<SpriteRenderer>();
    renderer.sprite = sprite;
    renderer.sortingOrder = -10;                              // draw behind the animals
}

private void MergeTilesIntoTexture()
{
    SpawnWorldTexture();                       // draw the whole map into one sprite

    foreach (GameObject tile in spawnedTiles)  // then remove the individual tiles
    {
        Destroy(tile);
    }
    spawnedTiles.Clear();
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
        float childWidth = parent.width / divisions;
        float childHeight = parent.height / divisions;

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
        if (mergeTilesAfterSpawn) MergeTilesIntoTexture();
        CreateEnvironment();
    }   
}
