using UnityEngine;
[CreateAssetMenu(menuName = "Animal/Species")]
public class Species : ScriptableObject
{
// PUBLIC VARIABLES
    public string speciesName;              // the display name for a species in the simulation
    public int population;                  // the total members of species in the simulation
    public double size;                     // the overall size of a species in meters (m); either height or width
    public double maxAge;                   // current age of the animal; measured in days
    public double maxHealth;                // the maximum currentHealth value an animal of this species can have
    public double maxEnergy;                // the maximum currentEnergy value an animal of this species can have
    public double maxCalories;              // the maximum currentCalories value an animal of this species can have; measured in calories (cal)
    public double caloriesLoss;             // the amount of calories a species expends passively; measured in calories per hour (cal/hr)
    public double maxHydration;             // the maximum currentHydration value an animal of this species can have; measured in milliliters (mm)
    public double hydrationLoss;            // the amount of hydration a species expends passively; measured in milliters per hour (mm/hr)
    public double preferredTemperature;     // the preferred tempature a species lives in; measured in kelvin (k)
    public double perceptionRadius;         // the range the determines how far a species can generally see; measured in meters (m)
    public Movement defaultMovement;        // a data stucture containing the movement capabilities of an species; measured in meters per second (m/s)
    public Behavior behavior;               // reference for calling on Behavior variables and functions
    public Reproduction reproduction;       // reference for calling on Reproduction variables and functions
// CONSTRUCTORd
    public Species(string speciesName, double size, double maxAge, double maxHealth, double maxCalories, double caloriesLoss, double maxHydration, double hydrationLoss, double preferredTemperature, double perceptionRadius, Movement defaultMovement, Reproduction reproduction)  // creates new instances of a species
    {
        speciesName = this.speciesName; 
        size = this.size; 
        caloriesLoss = this.caloriesLoss; 
        hydrationLoss = this.hydrationLoss; 
        preferredTemperature = this.preferredTemperature;
        perceptionRadius = this.perceptionRadius;
        defaultMovement = this.defaultMovement;
    }
    public Species() {}
// PUBLIC FUNCTIONS
}