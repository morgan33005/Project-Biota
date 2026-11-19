using System.Collections.Generic;
using UnityEngine;
public class Corpse : MonoBehaviour
{
    public bool rotting;
    public float decayDelay;
    public float decayTimer;
    public float calories;


public static readonly List<Corpse> All = new List<Corpse>();
void OnEnable()  { All.Add(this); }
void OnDisable() { All.Remove(this); }

    public void Decay()
    {
        decayTimer -= Time.deltaTime;

        if(decayTimer <= 0 && !rotting) {rotting = true; decayTimer = decayDelay;}
        if(decayTimer <= 0 && rotting) {Destroy(gameObject);}
        
    }
    void Start()
    {
        decayTimer = decayDelay;
    }
    void Update()
    {
        Decay();
        if(calories <= 0) {Destroy(gameObject);}
    }
}
