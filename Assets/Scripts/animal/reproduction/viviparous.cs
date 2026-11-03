using UnityEngine;
[CreateAssetMenu(menuName = "Animal/Reproduction/Viviparous")]
public class Viviparous : Reproduction 
{
    public double GestationPeriod{get; set;}
    public override void giveBirth()
    {
        
    }
}