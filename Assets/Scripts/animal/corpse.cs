using System.Collections.Generic;
using UnityEngine;
public class Corpse : MonoBehaviour
{
    public bool rotting;
    public float decayDelay;
    public float decayTimer;
    public float calories;

    public void Decay()
    {
        decayTimer -= Time.deltaTime;

        if(decayTimer <= 0 && !rotting) {rotting = true; decayTimer = decayDelay;}
        if(decayTimer <= 0 && rotting) {Destroy(gameObject);}
        
    }
    void Start()
    {
        decayTimer = decayDelay;
        calories = 1;
    }
    void Update()
    {
        Decay();
        if(calories <= 0) {Destroy(gameObject);}
    }
}
