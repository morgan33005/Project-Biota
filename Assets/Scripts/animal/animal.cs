using System;
using System.Collections.Generic;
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
    public void Move(Vector2 targetPosition)
    {
        rb.linearVelocity = (targetPosition-rb.position).normalized * Mathf.Min(animalSpecies.defaultMovement.walking, (targetPosition-rb.position).magnitude/Time.smoothDeltaTime);
    }
    public void Wander()
    {
        decisionTimer -= Time.deltaTime;
        currentPosition = transform.position;

        if(decisionTimer <= 0f)
        {
            targetPosition = currentPosition + UnityEngine.Random.insideUnitCircle * animalSpecies.perceptionRadius;
            targetPosition.x = Mathf.Clamp(targetPosition.x, 0, 19);
            targetPosition.y = Mathf.Clamp(targetPosition.y, -19, 0);
            decisionTimer = Time.timeScale;
        }

        Move(targetPosition);
    }
    public void TakeDamage(Animal attacker)
    {
        decisionTimer -= Time.deltaTime;
        if(decisionTimer <= 0f)
        {
            float finalDamage = attacker.animalSpecies.damage * (attacker.animalSpecies.size / animalSpecies.size);
            currentHealth -= finalDamage;
            decisionTimer = Time.timeScale;
            if(currentHealth <= 0)
            {
                GameObject corpse = new GameObject("Animal Corpse");
                corpse.transform.position = transform.position;
                corpse.AddComponent<SpriteRenderer>();
                
                Destroy(gameObject);
            }
        }
    }
    public void Hunt()
    {
        if (animalSpecies.speciesBehavior.speciesDiet.carnivore is true)
        {
            foreach (Animal target in All)
            {
                if (Array.Exists(animalSpecies.speciesBehavior.speciesDiet.primaryPrey, x => x == target.animalSpecies)) continue;
                float distance = Vector2.Distance(transform.position, target.transform.position);
                if (distance <= animalSpecies.perceptionRadius)
                {
                    if (distance <= 0.3)
                        {
                            target.TakeDamage(this);
                        }
                currentPosition = transform.position;
                targetPosition = target.transform.position;
                currentTarget = target;
                Move(targetPosition);
                }
                else {currentTarget = null;}
            }
        }
    }
    public void Eat() {}
    public void Drink() {}
    public void Rest() {}
    public void Reproduce() {}
// ----------------------------------------------------------

    void Start()
    {
        currentHealth = animalSpecies.maxHealth;
    }
        
    void Update()
    {
        if (Time.timeScale == 0f) return;

        Wander();
        Hunt();
    }
}