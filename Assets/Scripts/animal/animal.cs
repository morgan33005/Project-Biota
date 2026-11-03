using UnityEngine;
public class Animal : MonoBehaviour
{
// PUBLIC VARIABLES
    public int id{get; set;}                        // unique identification number for an animal of a species
    public Species species{get; set;}               // reference for calling on Species variables and functions
    public BiologicalSex biologicalSex{get; set;}   // reference for calling on BiologicalSex varaibles and functions
    public double currentAge{get; set;}             // current age of the animal
    public double currentHealth{get; set;}          // the current health of the animal
    public double currentEnergy{get; set;}          // the current energy of the animal
    public double currentCalories{get; set;}        // the current calories of the animal
    public double currentHydration{get; set;}       // the current hydration of the animal
    public double currentTemperature{get; set;}     // current tempature of the animal
    public double[] currentActivityCycle{get; set;} // an array containing the percentage of a day a animal will commit to an activity
// PUBLIC FUNCTIONS
    public void attack() // This function takes in the ID of another animal and uses it to lower the currentHealth of that creature.
    {
        
    }
    public void move() // This function handles how the creature moves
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

