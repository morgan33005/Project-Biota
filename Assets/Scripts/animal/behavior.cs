using UnityEngine;
[CreateAssetMenu(menuName = "Animal/Behavior")]
public class Behavior : ScriptableObject
{
// PUBLIC VARIABLES
    public double[] defaultActivityCycle;
    public Species[] threats;
    public double aggression;
    /* (Will Implement Further In Developement)
    public bool territorial;
    public double territorialAggressionModfier;
    public string shelter;
    public bool buildShelter;
    */
    public Diet diet;
// CONSTRUCTOR
    public Behavior(double[] defaultActivityCycle, Species[] threats, double aggression, Diet diet)
    {
        defaultActivityCycle = this.defaultActivityCycle;
        threats = this.threats;
        aggression = this.aggression;
        diet = this.diet;
    }
    public Behavior() {}
}
