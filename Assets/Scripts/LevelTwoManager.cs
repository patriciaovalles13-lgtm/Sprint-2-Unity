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
    [SerializeField] private PlayerController player;

    //Variables to hold the amount of shapes the player will need to click
    public int shapeAmount = 2;
    public int sequenceAmount = 1;
    
    private int currentShapeIndex = 0;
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
        }    
        //Debug.Log("End Choose Shapes");
    }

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

    public void CheckClickedShape(GameObject clickedObject) {
        Debug.Log("Check Clicked Shape Ran");

        Debug.Log("Clicked: " + clickedObject.name);
        ShapeIdentifier shapeID = clickedObject.GetComponent<ShapeIdentifier>();
        string clickedObjectName = shapeID.shapeName;
        Debug.Log("Clicked Shape: " + clickedObjectName);

        Debug.Log("Current Index " + currentShapeIndex);
        Debug.Log("Shape List Amount: " + objectSequence.Count);
        ShapeIdentifier currentIndexShape = objectSequence[currentShapeIndex].GetComponent<ShapeIdentifier>();
        string currentIndexShapeName = currentIndexShape.shapeName;
        Debug.Log("Current Shape: " + currentIndexShapeName);

        if(string.Equals(clickedObjectName, currentIndexShapeName, StringComparison.OrdinalIgnoreCase)) {
            currentShapeIndex++;
            if(currentShapeIndex >= sequenceAmount) {
                Debug.Log("win!");
                player.PlayerWin();
            }
            clickedSoFar += clickedObjectName + " ";
            Debug.Log("Correct Click!");
            player.UpdateOverlay("Correct Click! You have clicked " + clickedSoFar);
            
        } else {
            Debug.Log("Sorry, wrong click!");
            if(currentShapeIndex > 0){
                player.UpdateOverlay("Wrong Click Start From The Beginning Again :(");
                currentShapeIndex = 0;
                clickedSoFar = "";
            } else {
                player.UpdateOverlay("Wrong Click");
                clickedSoFar = "";
            }
            
        }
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
