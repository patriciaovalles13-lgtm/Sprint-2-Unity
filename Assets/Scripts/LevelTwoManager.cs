using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random; 


public class LevelTwoManager : MonoBehaviour
{
    //Array to store the shape prefabs to be spawned in later, List to store objects that the user wants
    //Another list to store the sequence the player has to click the objects in
    public GameObject[] AllShapeObjects;
    public List<GameObject> ShapesPlayerClicks = new List<GameObject>();
    public List<GameObject> objectSequence = new List<GameObject>();

    //Player so that the methods in that class can be called
    [SerializeField] private PlayerController player;

    //Variables to hold the amount of shapes the player will need to click
    public int shapeAmount = 2;
    public int sequenceAmount = 1;
    
    //Index for which shape in the sequence the player is at
    private int currentShapeIndex = 0;

    //String to update what the player has clicked so far
    public string clickedSoFar = "";

    //Will pick the amount of shapes the user wants on the screen with 4 being the maximum, additionally, it will be in a random order
    public void ChooseShapes() {
        if (AllShapeObjects != null) {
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
        } else {
            Debug.Log("Something Went Wrong");
        }  
        //Debug.Log("End Choose Shapes");
    }

    //Creates a random sequence for the player to get using the math function Random 
    public void CreateSequence() {
        Debug.Log("CreateSequenceRan");
        Debug.Log(sequenceAmount);
        for (int i = 0; i < sequenceAmount; i++) {
            int randomIndex = Random.Range(0, ShapesPlayerClicks.Count);
            Debug.Log(randomIndex);
            objectSequence.Add(ShapesPlayerClicks[randomIndex]);
            ShapeIdentifier shapeID = objectSequence[i].GetComponent<ShapeIdentifier>();
            Debug.Log("ShapeID " + shapeID.shapeName);
            //Debug.Log(i);
        }
    }

    //Will loop through all the shapes in the list and spawn them in
    public void SpawnShapes(){
        Debug.Log("Spawn Shapes Ran");

        Vector3 space = new Vector3(3f, 0f, 0f); 
        for (int i = 0; i < ShapesPlayerClicks.Count; i++) {
            //Moves the spawn position for each shape
            Vector3 spawnPosition = transform.position + (space * i);
            Debug.Log(spawnPosition);
            Instantiate(ShapesPlayerClicks[i], spawnPosition, Quaternion.identity);
            Debug.Log("spawned" + ShapesPlayerClicks[i]);
            Debug.Log("Spawned: " + ShapesPlayerClicks[i].name, ShapesPlayerClicks[i]);
        }
        //Debug.Log("End Shapwn Shapes");
    }

    //Checks if a shape was clicked, which shape was clicked, and if it is in the correct order
    public void CheckClickedShape(GameObject clickedObject) {
        Debug.Log("Check Clicked Shape Ran");

        //Gets the Clicked Shape
        Debug.Log("Clicked: " + clickedObject.name);
        ShapeIdentifier shapeID = clickedObject.GetComponent<ShapeIdentifier>();
        string clickedObjectName = shapeID.shapeName;
        Debug.Log("Clicked Shape: " + clickedObjectName);

        //Gets next shape of the sequence
        Debug.Log("Current Index " + currentShapeIndex);
        Debug.Log("Shape List Amount: " + objectSequence.Count);
        ShapeIdentifier currentIndexShape = objectSequence[currentShapeIndex].GetComponent<ShapeIdentifier>();
        string currentIndexShapeName = currentIndexShape.shapeName;
        Debug.Log("Current Shape: " + currentIndexShapeName);

        //Checks if the shape clicked is the next shape in the sequence
        if(string.Equals(clickedObjectName, currentIndexShapeName, StringComparison.OrdinalIgnoreCase)) {
            currentShapeIndex++;
            if(currentShapeIndex >= sequenceAmount) {
                Debug.Log("win!");
                player.PlayerWin();
            }
            clickedSoFar += clickedObjectName + " ";
            Debug.Log("Correct Click!");
            //Updates UI
            player.UpdateOverlay("Correct Click! You have clicked " + clickedSoFar);
            
        } else {
            Debug.Log("Sorry, wrong click!");
            if(currentShapeIndex > 0){
                //Updates UI
                player.UpdateOverlay("Wrong Click Start From The Beginning Again :(");
                currentShapeIndex = 0;
                clickedSoFar = "";
            } else {
                //Updates UI
                player.UpdateOverlay("Wrong Click");
                clickedSoFar = "";
            }
            
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Level 2 Manager Started");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
