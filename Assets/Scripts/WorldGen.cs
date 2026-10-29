using UnityEngine;
using System.IO;
using System.Linq;

public class WorldGen : MonoBehaviour
{
    public string ePath;
    public string gPath;
    private readonly (int elevation, Color32 color)[] palette =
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
    private int[] pixelElevations = new int[0];
    private char[] pixelTypes = new char[0];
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
        getPixelElevations();
        getPixelClassifications();
        SpawnWorld();
    }

    public void getPixelElevations(){
        //Translate PNG to Pixel array
        byte[] eBytes = File.ReadAllBytes(ePath);
        Texture2D texture = new Texture2D(2,2);
        texture.LoadImage(eBytes);
        Color32[] ePixels = texture.GetPixels32();
        
        //compare every elevation pixel with the known elevation colors to determine which is closest
        for(int i = 0; i < ePixels.Length; i++){
            int elevation = GetElevation(ePixels[i]);
            pixelElevations = pixelElevations.Append(elevation).ToArray();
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

    public void getPixelClassifications(){
        byte[] gBytes = File.ReadAllBytes(gPath);
        Texture2D texture = new Texture2D(2,2);
        texture.LoadImage(gBytes);
        Color32[] gPixels = texture.GetPixels32();

        for(int i = 0; i < gPixels.Length; i++){
           char terrain = GetTerrain(gPixels[i]);
           pixelTypes = pixelTypes.Append(terrain).ToArray();
        }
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
