using UnityEngine;
[CreateAssetMenu(menuName = "Animal/Species")]
public class Species : ScriptableObject
{
// PUBLIC VARIABLES

    public string speciesName;                  // the display name for a species in the simulation
    public int population;                      // the total members of species in the simulation
    public float size;                          // the overall size of a species in meters (m); either height or width
    public float maxAge;                        // current age of the animal; measured in days
    public float maxHealth;                     // the maximum currentHealth value an animal of this species can have
    public float maxEnergy;                     // the maximum currentEnergy value an animal of this species can have
    public float maxCalories;                   // the maximum currentCalories value an animal of this species can have; measured in calories (cal)
    public float caloriesLoss;                  // the amount of calories a species expends passively; measured in calories per hour (cal/hr)
    public float maxHydration;                  // the maximum currentHydration value an animal of this species can have; measured in milliliters (mm)
    public float hydrationLoss;                 // the amount of hydration a species expends passively; measured in milliters per hour (mm/hr)
    public float preferredTemperature;          // the preferred tempature a species lives in; measured in kelvin (k)
    public float perceptionRadius;              // the range the determines how far a species can generally see; measured in meters (m)
    public float damage;                        // amount of damage this species does
    public Movement defaultMovement;            // a data stucture containing the movement capabilities of an species; measured in meters per second (m/s)
    public Behavior speciesBehavior;            // reference for calling on Behavior variables and functions
    //---------------
    public bool poisonous;
    public bool venomous;
    //---------------
    public bool oviparous;
    public float gestationPeriod;
    public int litterSize;
// PUBLIC FUNCTIONS
    public void GiveBirth() {}
}