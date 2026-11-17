[System.Serializable]
public struct Diet
{
    public bool carnivore;
    public bool herbivore;
    public Species[] primaryPrey;                   // an array of species that are considered food to this species
    public Species[] primaryPlant;                  // an array of plants that are considered food to this species
}