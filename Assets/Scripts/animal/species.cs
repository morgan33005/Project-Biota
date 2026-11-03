using UnityEngine;
[CreateAssetMenu(menuName = "Animal/Species")]
public class Species : ScriptableObject
{
// PUBLIC VARIABLES
    public string speciesName{get; set;}            // the display name for a species in the simulation
    public int population{get; set;}                // the total members of species in the simulation
    public double size{get; set;}                   // the overall size of a species in meters (m); either height or width
    public double maxAge{get; set;}                 // current age of the animal; measured in days
    public double maxHealth{get; set;}              // the maximum currentHealth value an animal of this species can have
    public double maxEnergy{get; set;}              // the maximum currentEnergy value an animal of this species can have
    public double maxCalories{get; set;}            // the maximum currentCalories value an animal of this species can have; measured in calories (cal)
    public double caloriesLoss{get; set;}           // the amount of calories a species expends passively; measured in calories per hour (cal/hr)
    public double maxHydration{get; set;}           // the maximum currentHydration value an animal of this species can have; measured in milliliters (mm)
    public double hydrationLoss{get; set;}          // the amount of hydration a species expends passively; measured in milliters per hour (mm/hr)
    public double preferredTemperature{get; set;}   // the preferred tempature a species lives in; measured in kelvin (k)
    public double perceptionRadius{get; set;}       // the range the determines how far a species can generally see; measured in meters (m)
    public Movement defaultMovement{get; set;}      // a data stucture containing the movement capabilities of an species; measured in meters per second (m/s)
    public Behavior behavior{get; set;}             // reference for calling on Behavior variables and functions
    public Reproduction reproduction{get; set;}     // reference for calling on Reproduction variables and functions
// PUBLIC FUNCTIONS
}