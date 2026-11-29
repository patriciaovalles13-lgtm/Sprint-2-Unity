using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class BoardSpawner : MonoBehaviour
{
    // Prefab that will be spawned as a new board
    public GameObject boardPrefab;

    // Dropdown that lets the player select a grid size
    public TMP_Dropdown gridSizeDropdown;

    // Camera used to create the raycast
    public Camera playerCamera;

    // Layer used to identify the floor
    public LayerMask floorLayer;

    // Reference to the main game manager
    public LightsOutManager gameManager;

    // The panel that contains the board spawn menu
    public GameObject spawnMenuPanel;

    // Checks whether the player is currently placing a board
    private bool waitingForPlacement = false;

    // Called when the player presses the Spawn Board button
    public void StartSpawningBoard()
    {
        // Waits for the player to click a location on the floor
        waitingForPlacement = true;
    }

    // Runs every frame
    void Update()
    {
        // Does nothing if the player has not pressed Spawn Board
        if (!waitingForPlacement)
            return;

        // Checks whether the player left-clicks
        if (Input.GetMouseButtonDown(0))
        {
            // Prevents the UI click from spawning a board
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            // Attempts to spawn the board at the clicked position
            SpawnBoardAtMousePosition();
        }
    }

    // Finds the clicked floor position and creates the board
    void SpawnBoardAtMousePosition()
    {
        // Creates a ray from the camera through the mouse position
        Ray ray = playerCamera.ScreenPointToRay(
            Input.mousePosition
        );

        RaycastHit hit;

        // Checks whether the ray hits the floor
        if (Physics.Raycast(ray, out hit, 100f, floorLayer))
        {
            // Gets the selected dropdown option
            // Options must be 3x3, 4x4, 5x5, and 6x6
            int selectedSize = gridSizeDropdown.value + 3;

            // Creates a new board at the clicked floor position
            GameObject newBoard = Instantiate(
                boardPrefab,
                hit.point,
                Quaternion.identity
            );

            // Gets the LightsOutBoard script from the new board
            LightsOutBoard board =
                newBoard.GetComponent<LightsOutBoard>();

            // Creates the tiles using the selected grid size
            board.CreateBoard(selectedSize);

            // Registers the board with the main game manager
            gameManager.RegisterBoard(board);

            // Stops waiting for the placement click
            waitingForPlacement = false;

            // Hides the spawn menu panel
            spawnMenuPanel.SetActive(false);
        }
        else
        {
            // Displays a message if the player did not click the floor
            Debug.Log("Please click on the floor to place the board.");
        }
    }
}