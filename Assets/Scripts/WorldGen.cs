using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class WorldGen : MonoBehaviour
{
    public string ePath; //path to elevation map
    public string tPath; //path to terrain map
    public double compressionRatio; //ratio for pixelation
    private int mapWidth; //global width initializations
    private int worldWidth;

    private readonly (int elevation, Color32 color)[] palette = //palette for elevation map translation
    {
        (19, new Color32(255, 212, 212, 255)),
        (18, new Color32(255, 169, 169, 255)),
        (17, new Color32(255, 125, 125, 255)),
        (16, new Color32(255,  83,  83, 255)),
        (15, new Color32(255,  86,  64, 255)),
        (14, new Color32(255, 129,  64, 255)),
        (13, new Color32(255, 172,  64, 255)),
        (12, new Color32(255, 213,  64, 255)),
        (11, new Color32(253, 255,  64, 255)),
        (10, new Color32(214, 255,  64, 255)),
        (9, new Color32(170, 255,  64, 255)),
        (8, new Color32(129, 255,  64, 255)),
        (7, new Color32( 90, 255,  64, 255)),
        (6, new Color32( 64, 255,  77, 255)),
        (5, new Color32( 64, 255, 118, 255)),
        (4, new Color32( 64, 255, 157, 255)),
        (3, new Color32( 64, 255, 195, 255)),
        (2, new Color32( 64, 255, 235, 255)),
        (1, new Color32( 64, 241, 255, 255)),
        (0, new Color32( 64, 208, 255, 255))
    };
    private int[] pixelElevations = new int[0]; //global initializations for the arrays holding pixel data
    private char[] pixelTerrains = new char[0];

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
    
    void Start()
    {
        getPixelElevations();
        Debug.Log($"Pixel Elevations length {pixelElevations.Length}");
        getPixelTerrains();
        Debug.Log($"Pixel Terrain length {pixelTerrains.Length}");
        pixelElevations = PixelateArray(pixelElevations, mapWidth, worldWidth);
        pixelTerrains = PixelateArray(pixelTerrains, mapWidth, worldWidth);
        SpawnWorld();
    }

    //loop through the pixels of the elevation map and call GetElevation on each
    public void getPixelElevations(){
        //Translate PNG to Pixel array
        byte[] eBytes = File.ReadAllBytes(ePath);
        Texture2D texture = new Texture2D(2,2);
        texture.LoadImage(eBytes);
        Color32[] ePixels = texture.GetPixels32();
        pixelElevations = new int[ePixels.Length];

        //Get the width of the map and figure out the compressed width from the ratio. This will be used during world spawn
        mapWidth = texture.width;
        worldWidth = (int)(mapWidth * compressionRatio);
        
        //compare every elevation pixel with the known elevation colors to determine which is closest
        for(int i = 0; i < ePixels.Length; i++){
            pixelElevations[i] = GetElevation(ePixels[i]);
        }        
    }

    //Take in a pixel and return its elevation class 0-19
    public int GetElevation(Color32 pixel){
        int closestElevation = -1;
        long minDistance = long.MaxValue;

        foreach (var entry in palette)
        {
            long r = pixel.r - entry.color.r;
            long g = pixel.g - entry.color.g;
            long b = pixel.b - entry.color.b;

            long distance = r * r + g * g + b * b;

            if (distance < minDistance)
            {
                minDistance = distance;
                closestElevation = entry.elevation;
            }
        }

        return closestElevation;
    }

    public void getPixelTerrains(){
        // Load elevation image to get its dimensions
        byte[] eBytes = File.ReadAllBytes(ePath);
        Texture2D eTexture = new Texture2D(2, 2);
        eTexture.LoadImage(eBytes);

        // Load terrain image
        byte[] tBytes = File.ReadAllBytes(tPath);
        Texture2D tTexture = new Texture2D(2, 2);
        tTexture.LoadImage(tBytes);

        // Resize terrain image to match elevation image
        RenderTexture rt = RenderTexture.GetTemporary(eTexture.width, eTexture.height, 0, RenderTextureFormat.ARGB32);

        Graphics.Blit(tTexture, rt);

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;

        Texture2D resizedTexture = new Texture2D(eTexture.width, eTexture.height, TextureFormat.RGBA32, false);

        resizedTexture.ReadPixels(new Rect(0, 0, eTexture.width, eTexture.height),0,0);

        resizedTexture.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);

        // Extract resized pixels
        Color32[] tPixels = resizedTexture.GetPixels32();
        pixelTerrains = new char[tPixels.Length];

        for(int i = 0; i < tPixels.Length; i++){
            pixelTerrains[i] = GetTerrain(tPixels[i]);
        }

        // Cleanup
        Destroy(eTexture);
        Destroy(tTexture);
        Destroy(resizedTexture);
    }

    public char GetTerrain(Color32 pixel){
        // Replace these values with the RGB color of your water.
        Color32 waterColor = new Color32(170, 211, 223, 255);

        int r = pixel.r - waterColor.r;
        int g = pixel.g - waterColor.g;
        int b = pixel.b - waterColor.b;

        int distance = r * r + g * g + b * b;

        // Adjust this threshold based on your image.
        int threshold = 30;

        if (distance <= threshold * threshold)
        {
            return 'W';
        }

        return 'G';
    }

    public T[] PixelateArray<T>(T[] original, int sourceWidth, int targetWidth){
        int blockSize = sourceWidth / targetWidth;
        int targetHeight = original.Length / sourceWidth;

        int pixelatedWidth = targetWidth;
        int pixelatedHeight = targetHeight / blockSize;

        T[] result = new T[pixelatedWidth * pixelatedHeight];

            for (int y = 0; y < pixelatedHeight; y++){
                for (int x = 0; x < pixelatedWidth; x++){
                    Dictionary<T, int> frequency = new Dictionary<T, int>();

                    // Examine every pixel in the square
                    for (int by = 0; by < blockSize; by++){
                        for (int bx = 0; bx < blockSize; bx++){
                            int sourceX = x * blockSize + bx;
                            int sourceY = y * blockSize + by;

                            int index = sourceY * sourceWidth + sourceX;

                            T value = original[index];

                            if (!frequency.ContainsKey(value))
                                frequency[value] = 0;

                            frequency[value]++;
                        }
                    }

                    // Find the most frequent value
                    T mostCommon = frequency
                        .OrderByDescending(pair => pair.Value)
                        .First().Key;

                    result[y * pixelatedWidth + x] = mostCommon;
                }
            }

        return result;
    }

    public void SpawnWorld(){
        int worldHeight = pixelElevations.Length/worldWidth;
        Debug.Log($"world width: {worldWidth}");
        Debug.Log($"world height: {worldHeight}");
        for(int i=0; i < worldHeight; i++){
            for(int j=0; j < worldWidth; j++){
                Vector3 spawnPos = new Vector3(j, i, 0);
                int elevation = pixelElevations[i * worldWidth +j];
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
