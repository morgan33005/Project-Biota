using System;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using Unity.VisualScripting;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Animal : MonoBehaviour
{
// PUBLIC VARIABLES

    public int id;                              // unique identification number for an animal of a species
    public Species animalSpecies;                     // reference for calling on Species variables and functions
    //public BiologicalSex biologicalSex;         // a flag for determining the sex of a creature; 0 = female, 1 = male
    public float currentAge;                    // current age of the animal
    public float currentHealth;                 // the current health of the animal
    public float currentEnergy;                 // the current energy of the animal
    public float currentCalories;               // the current calories of the animal
    public float currentHydration;              // the current hydration of the animal
    public float currentTemperature;            // current tempature of the animal
    public float[] currentActivityCycle;        // an array containing the percentage of a day a creature will commit to an activity; hunting/foraging, searching for water, sleeping
    public float decisionTimer;                 // internal timer that decides how often an animal updates its activity
    public Vector2 currentPosition;             // current position of the animal
    public Vector2 targetPosition;              // current position that the animal is targeting
    public Animal currentTarget;                // current animal that this animal is targeting
    float attackTimer;
    float moveTimer;
    float eatTimer;
    float existTimer;
    bool resting;
    bool fleeing;
    
// PUBLIC FUNCTIONS
    Rigidbody2D rb;
    public static readonly List<Animal> All = new List<Animal>();
    void OnEnable()  { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.mass = animalSpecies.size;                 
        rb.freezeRotation = true;                  
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }
    public void Move(Vector2 targetPosition, Gait gait = Gait.walk)
    {
        Vector2 toTarget = targetPosition - rb.position;
        float speed = animalSpecies.defaultMovement.walking;
        if (currentEnergy > 0f)
        {
            if (gait == Gait.run) {speed *= 1.5f;}
            else if (gait == Gait.sprint) {speed *= 2.0f;}
        }
        float maxStep = toTarget.magnitude / Time.fixedDeltaTime;
        rb.linearVelocity = toTarget.normalized * Mathf.Min(speed, maxStep);
        moveTimer -= Time.deltaTime;
        if(moveTimer <= 0) {currentEnergy -= speed/animalSpecies.defaultMovement.walking - 1; moveTimer = 1;}
}
    public void Wander()
    {
        decisionTimer -= Time.deltaTime;
        currentPosition = transform.position;

        if(decisionTimer <= 0 || currentPosition == targetPosition)
        {
            targetPosition = currentPosition + UnityEngine.Random.insideUnitCircle * animalSpecies.perceptionRadius;
            targetPosition.x = Mathf.Clamp(targetPosition.x, 0, WorldData.worldWidth); //Prevent the animal from moving outside of the map
            targetPosition.y = Mathf.Clamp(targetPosition.y, 0, (WorldData.pixelElevations.Length)/WorldData.worldWidth);
            decisionTimer = Time.timeScale;
        }
        Move(targetPosition);
        targetPosition = targetPosition + UnityEngine.Random.insideUnitCircle;
    }
    public void TakeDamage(Animal attacker)
    {
        currentHealth -= attacker.animalSpecies.damage * (attacker.animalSpecies.size / animalSpecies.size);
        resting = false;
        if(currentHealth <= 0)
        {
            GameObject body = new GameObject("Animal Corpse");
            body.transform.position = transform.position;
            body.AddComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite;
            Corpse corpse = body.AddComponent<Corpse>();
                corpse.calories = animalSpecies.maxHealth * animalSpecies.size;
                corpse.decayDelay = 60.0f;
            Destroy(gameObject);
        }
    }
    public void Hunt()
    {
        if(currentCalories == animalSpecies.maxCalories * 0.6f) {return;}    
        if(animalSpecies.speciesBehavior == null) {return;}
        if(animalSpecies.speciesBehavior.speciesDiet.carnivore)
        {
            Animal closestAnimal = null;
            float closestDistance = animalSpecies.perceptionRadius;
            foreach (Animal target in All)
            {
                if(target == this) {continue;}
                if (!Array.Exists(animalSpecies.speciesBehavior.speciesDiet.primaryPrey, x => x == target.animalSpecies)) {continue;}
                float distance = Vector2.Distance(transform.position, target.transform.position);
                if(distance < closestDistance) {closestDistance = distance; closestAnimal = target;}
            }
            currentTarget = closestAnimal;
            if(currentTarget == null) {return;}
            Move(currentTarget.transform.position, Gait.run);
            decisionTimer-= Time.deltaTime;
            if (closestDistance <= 0.4 && decisionTimer <= 0) {currentTarget.TakeDamage(this); decisionTimer = 1; }
        }
        if(animalSpecies.speciesBehavior.speciesDiet.herbivore)
        {
            
        }
    }
    public bool Flee()
    {
        Animal closestThreat = null;
        float closestDistance = animalSpecies.perceptionRadius;
        foreach (Animal target in All)
        {
            if(target == this) {continue;}
            if (!Array.Exists(animalSpecies.speciesBehavior.primaryPredators, x => x == target.animalSpecies)) {continue;}
            float distance = Vector2.Distance(transform.position, target.transform.position);
            if(distance < closestDistance) {closestDistance = distance; closestThreat = target;}
        }
        if(closestThreat == null) {return false;}
        Vector2 destination = (Vector2)transform.position + ((Vector2)transform.position - (Vector2)closestThreat.transform.position) * animalSpecies.perceptionRadius;
        if(animalSpecies.size <= closestThreat.animalSpecies.size) {
            if(Vector2.Distance(transform.position, closestThreat.transform.position) <= 5*animalSpecies.perceptionRadius)
            {
                Move(destination,Gait.sprint);  
                return true;   
            }
            
        }
        return false;
    }
    public bool Eat()
    {
        if(animalSpecies.speciesBehavior == null) {return false;}
        if(!animalSpecies.speciesBehavior.speciesDiet.carnivore) {return false;}
        if(currentCalories == animalSpecies.maxCalories * 0.6f) {return false;}

        Corpse closestCorpse = null;
        float closestDistance = animalSpecies.perceptionRadius;
        foreach(Corpse target in Corpse.All)
        {
            if(target.rotting) {continue;}
            float distance = Vector2.Distance(transform.position, target.transform.position);
            if(distance < closestDistance) {closestDistance = distance; closestCorpse = target;}
        }
        if(closestCorpse == null) {return false;}
        if(closestDistance > 0.4f)
        {
            Move(closestCorpse.transform.position);
            return true;
        }
        rb.linearVelocity = Vector2.zero;
        decisionTimer -= Time.deltaTime;
        if(decisionTimer <= 0)
        {
            closestCorpse.calories -= 10 * animalSpecies.size;
            currentCalories += 10 * animalSpecies.size;
            decisionTimer = 1;
        }
        return true;
    }
    
    public void Drink() {}
    public void Idle()
    {
        rb.linearVelocity = Vector2.zero; 
        decisionTimer -= Time.deltaTime;
        if(!(currentEnergy <= animalSpecies.maxEnergy && currentCalories >= animalSpecies.maxCalories * 0.2f)) {return;}
        float gain = Mathf.Min(animalSpecies.caloriesLoss * Time.deltaTime, animalSpecies.maxEnergy - currentEnergy);
        float cost = gain * 2.0f;
        currentEnergy += gain;
        currentCalories -= cost;
    }
    public void Sleep() {}
    public void Reproduce() {}
// ----------------------------------------------------------

    void Start()
    {
        currentHealth = animalSpecies.maxHealth;
        currentCalories = animalSpecies.maxCalories;
        currentEnergy = animalSpecies.maxEnergy;
    }
        
    void Update()
    {
        if (Time.timeScale == 0f) return;
        if(Flee()) return;
        if (currentEnergy <= animalSpecies.maxEnergy * 0.2f) resting = true;
        else if (currentEnergy >= animalSpecies.maxEnergy * 1.0f || currentCalories <= animalSpecies.maxCalories * 0.2f) resting = false;

        if (resting) currentTarget = null; else Hunt();

        if (currentTarget == null && !Eat())
        {
            if (resting) Idle();
            else Wander();
        }

        decisionTimer -= Time.deltaTime;
        if(decisionTimer <= 0)
        {
            currentCalories -= animalSpecies.caloriesLoss;
            decisionTimer = 1;
        }
    }
}