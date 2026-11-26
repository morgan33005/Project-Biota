using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnvironmentBlock{
    public int layer;

     // Position and dimensions
    public double x;
    public double y;
    public double width;
    public double height;

    // Blocks contained inside this block
    public List<EnvironmentBlock> children = new List<EnvironmentBlock>();

    // Variables specific to each layer
    public WorldVariables worldVariables;
    public RegionVariables regionVariables;
    public SubRegionVariables tileVariables;
}

[Serializable]
public class WorldVariables{
    public double temperature;
    public double humidity;
    public double precipitation;
    public Vector2 wind;
}

[Serializable]
public class RegionVariables{
    public double temperature_variance;
    public double humidity_variance;
    public double precipitation_variance;
}

[Serializable]
public class SubRegionVariables{
    public double avg_elevation;
    public double vegetation_density;
}
