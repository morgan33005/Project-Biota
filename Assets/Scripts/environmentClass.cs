using UnityEngine;
public class environmentClass : MonoBehaviour
{
    public double temperature;      // measured in kelvin(K)
    public double humidity;         // measured in relative humidity(%); 0 <= humidity >= 100
    public double percipitation;    // measured in millimeters per hour (mm/hr)
    public vector2 wind;            // measured in meters per second (m/s)
    public boolean[] seasons;       // each index in the array is a flag; 0 = spring, 1 = summer, 2 = fall, 3 = winter

    public void rain(){             // function that causes rain to pour by the intensity of the percipitation variable

    }
    public void torando(){          // function causes a torando to spawn
        
    }
//-----------------------------------------------------------------
    void Start()
    {

    }

    void Update()
    {

    }
}

public class regionClass : environmentClass
{
    public double temperatureModifier;      // coeffiecient that adjust the local temparature
    public double humidityModifier;         // coeffiecient that adjust the local humidy
    public double percipitationModifier;    // coeffiecient that adjust the local humidy
    public vector2 windModifier;            // multiply vector that adjust local direction and strength.
    public double altitude;                 // the local altitude for a region measured in meters(m)
    public double vegetationDensity;         // density of vegetation measured in average of all population per meter (avg(#/m))
//--------------------------------------------------------------------
    void Start()
    {

    }

    void Update()
    {

    }
}