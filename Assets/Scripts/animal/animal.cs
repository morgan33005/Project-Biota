using UnityEngine;
public class Animal : MonoBehaviour
{
// PUBLIC VARIABLES
    public int id;                              // unique identification number for an animal of a species
    public Species species;                     // reference for calling on Species variables and functions
    public BiologicalSex biologicalSex;         // a flag for determining the sex of a creature; 0 = female, 1 = male
    public double currentAge;                   // current age of the animal
    public double currentHealth;                // the current health of the animal
    public double currentEnergy;                // the current energy of the animal
    public double currentCalories;              // the current calories of the animal
    public double currentHydration;             // the current hydration of the animal
    public double currentTemperature;           // current tempature of the animal
    public double[] currentActivityCycle;       // an array containing the percentage of a day a creature will commit to an activity
// PUBLIC FUNCTIONS
    public void attack()
    {
        
    }
    public void move()
    {
        
    }
    public void sleep()
    {
        
    }
    public void drink()
    {
        
    }
    public void mate()
    {
        
    }
// ----------------------------------------------------------
    void Start()
    {

    }

    
    void Update()
    {
        if (Time.timeScale == 0f){return;}

        Vector2 currentPos = transform.position;
        int num1 = Random.Range(0, 99);
        if(num1 < 15){ //move right
            if(currentPos.x + (species.defaultMovement.walking/50) < 12.5){ //if new position would not put parts of the dot outside of the map (boundary is currently hard coded)
                Vector3 movement = new Vector3(1f, 0f, 0f) * species.defaultMovement.walking * Time.deltaTime;
                transform.Translate(movement);
            }
        }
        else if(num1 < 30){ //move left
            if(currentPos.x - (species.defaultMovement.walking/50) > -12.5){
                Vector3 movement = new Vector3(-1f, 0f, 0f) * species.defaultMovement.walking * Time.deltaTime;
                transform.Translate(movement);
            }
        }
        else if(num1 < 45){ //move up
            if(currentPos.y + (species.defaultMovement.walking/50) < 12.5){
                Vector3 movement = new Vector3(0f, 1f, 0f) * species.defaultMovement.walking * Time.deltaTime;
                transform.Translate(movement);
            }    
        }
        else if(num1 < 60){ //move down
            if(currentPos.y - (species.defaultMovement.walking/50) > -12.5){
                Vector3 movement = new Vector3(0f, -1f, 0f) * species.defaultMovement.walking * Time.deltaTime;
                transform.Translate(movement);
            }
        }
        else if(num1 < 70){
            Debug.Log("WHAAAA IM A RHINO!!!");
        }
        else if(num1 < 80){
            Debug.Log("What? Im not walking?");
        }
        else if(num1 < 90){
            Debug.Log("OI! IM WALKIN ERE!");
        }
        else if(num1 < 100){
            Debug.Log("rawr");
        }
    }
}

