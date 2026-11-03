using UnityEngine;
public abstract class Reproduction : ScriptableObject
{
    
    public int LitterSize{get; set;}
    public double BirthRetention{get; set;}
    public double SpermRetention{get; set;}
    public abstract void giveBirth();
}