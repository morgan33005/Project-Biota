using UnityEngine;
public abstract class Reproduction : ScriptableObject
{
    
    public int litterSize;
    public double birthRentention;
    public double spermRention;
    public abstract void giveBirth();
}