using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnvironmentBlock{
    public int layer;       // depth within the tree (0 = Environment, 1 = Region, 2 = Sub-Region)

    public float x;        // x-axis coordinates of the origin of a section
    public float y;        // y-axis coordinates of the origin of a section
    public float width;    // width of a section
    public float height;   // height of a section
    
    [SerializeReference]
    public List<EnvironmentBlock> children = new List<EnvironmentBlock>();  // List of all subsections derived from this section

    public WorldVariables worldVariables;       // variables for layer 0 secitions
    public RegionVariables regionVariables;     // variables for layer 1 secitions
    public SubRegionVariables tileVariables;    // variables for layer 2 secitions
}

[Serializable]
public class WorldVariables{
    public float temperature;
    public float humidity;
    public float precipitation;
    public Vector2 wind;
}

[Serializable]
public class RegionVariables{
    public float temperatureVariance;
    public float humidityVariance;
    public float precipitationVariance;
}

[Serializable]
public class SubRegionVariables{
    public float averageElevation;
    public float vegetationDensity;
}
