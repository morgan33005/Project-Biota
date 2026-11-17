using UnityEngine;
[CreateAssetMenu(menuName = "Animal/Behavior")]
public class Behavior : ScriptableObject
{
// PUBLIC VARIABLES
    public double[] defaultActivityCycle;           // an array containing the percentage of a day species will commit to an activity
    //public Species[] primaryPrey;                   // an array of species that are considered food to this species
    //public Species[] primaryPlant;                  // an array of plants that are considered food to this species
    public Species[] primaryPredators;              // an array of species that are considered threats to this species
    public double aggression;                       // a scale of how likely a species is to attack another creature
    public bool territorial;                        // a flag that determines whether an animal is territorial
    public double territorialAggressionModfier;     // a multiplier that determines a creatures aggression when in it's territory
    public bool buildShelter;                      // a flag that determines whether a creature constructs a type of shelter.
    /*public Shelter shelter;                       // a reference to the kind of shelter a creature will build/inhabit*/
    public Diet speciesDiet;                               // a structure of variables related to a creatures diet
// PUBLIC FUNCTIONS
    public void ConstructShelter() {}
}
