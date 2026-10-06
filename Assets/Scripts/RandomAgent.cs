using UnityEngine;

//NOTES
/*With the vector transoforms, a movement speed of 5 translates to moving 0.1 units in unity*/

public class RandomAgent : MonoBehaviour
{
    public float moveSpeed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f){return;}

        Vector2 currentPos = transform.position;
        int num1 = Random.Range(0, 99);
        if(num1 < 15){ //move right
            if(currentPos.x + (moveSpeed/50) < 12.5){ //if new position would not put parts of the dot outside of the map (boundary is currently hard coded)
                Vector3 movement = new Vector3(1f, 0f, 0f) * moveSpeed * Time.deltaTime;
                transform.Translate(movement);
            }
        }
        else if(num1 < 30){ //move left
            if(currentPos.x - (moveSpeed/50) > -12.5){
                Vector3 movement = new Vector3(-1f, 0f, 0f) * moveSpeed * Time.deltaTime;
                transform.Translate(movement);
            }
        }
        else if(num1 < 45){ //move up
            if(currentPos.y + (moveSpeed/50) < 12.5){
                Vector3 movement = new Vector3(0f, 1f, 0f) * moveSpeed * Time.deltaTime;
                transform.Translate(movement);
            }    
        }
        else if(num1 < 60){ //move down
            if(currentPos.y - (moveSpeed/50) > -12.5){
                Vector3 movement = new Vector3(0f, -1f, 0f) * moveSpeed * Time.deltaTime;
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
