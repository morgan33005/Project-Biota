using UnityEngine;

[CreateAssetMenu(menuName = "Animal/Diet/Carnivore")]
public class Carnivore : Diet
{
    public Species prey;
    public Vector2 target;
    public override void eat()
    {
        
    }
    
}