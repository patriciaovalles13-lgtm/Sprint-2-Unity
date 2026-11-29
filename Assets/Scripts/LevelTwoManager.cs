
using UnityEngine;
using System.Collections.Generic;


public class LevelTwoManager : MonoBehaviour
{
    //Array to store the shape prefabs to be spawned in later, List to store objects that the user wants
    //Another list to store the sequence the player has to click the objects in
    public GameObject[] AllShapeObjects;
    public List<GameObject> ShapesPlayerClicks = new List<GameObject>();
    public List<GameObject> objectSequence = new List<GameObject>();

    //Variables to hold the amount of shapes the player will need to click
    public int shapeAmount = 2;
    public int sequenceAmount = 1;
    
    //The starting location of where the shapes spawn
    //public Vector3 startCoordinate = new Vector3(0f, 1f, 3f);

    //Will pick the amount of shapes the user wants on the screen with 4 being the maximum, additionally, it will be in a random order
    public void ChooseShapes() {
        //Debug.Log("Choose Shapes Ran");
        ShapesPlayerClicks.Clear();

        // Create a temporary copy so the List created does not get deleted
        List<GameObject> tempList = new List<GameObject>(AllShapeObjects);

        Debug.Log(shapeAmount);
        for (int i = 0; i < shapeAmount; i++)
        {
            // Random Range being used to randomize how the objects display
            int randomIndex = Random.Range(0, tempList.Count);
            Debug.Log(randomIndex);
            ShapesPlayerClicks.Add(tempList[randomIndex]);
            // Prevents duplicates
            tempList.RemoveAt(randomIndex); 
        }
        
        //Debug.Log("End Choose Shapes");
    }

    public void CreateSequence() {

    }

    public void SpawnShapes(){
        Debug.Log("Spawn Shapes Ran");

        Vector3 space = new Vector3(3f, 0f, 0f); 
        for (int i = 0; i < ShapesPlayerClicks.Count; i++) {
            Vector3 spawnPosition = transform.position + (space * i);
            Debug.Log(spawnPosition);
            Instantiate(ShapesPlayerClicks[i], spawnPosition, Quaternion.identity);
            Debug.Log("spawned" + ShapesPlayerClicks[i]);
            Debug.Log("Spawned: " + ShapesPlayerClicks[i].name, ShapesPlayerClicks[i]);
        }
        //Debug.Log("End Shapwn Shapes");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Level 2 Manager Started");
        //ChooseShapes();
        //SpawnShapes();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
