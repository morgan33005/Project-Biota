using UnityEngine;
[CreateAssetMenu(menuName = "Animal/Behavior")]
public class Behavior : ScriptableObject
{
// PUBLIC VARIABLES
    public double[] defaultActivityCycle{get; set;}         // an array containing the percentage of a day species will commit to an activity
    public Species[] threats{get; set;}                     // an array of species that are considered threats to a species
    public double aggression{get; set;}                     // a scale of how likely a species is to attack another creature
    public bool territorial{get; set;}                      // a flag that determines whether an animal is territorial
    public double territorialAggressionModfier{get; set;}   // a multiplier that determines a creatures aggression when in it's territory
    public bool buildShelter{get; set;}                     // a flag that determines whether a creature constructs a type of shelter.
    /*public Shelter shelter{get; set;}                     // a reference to the kind of shelter a creature will build/inhabit*/
    public Diet diet{get; set;}                             // a reference to Diet functions and variables
}
