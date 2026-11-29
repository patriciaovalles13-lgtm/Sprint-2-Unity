using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class LightsOutManager : MonoBehaviour
{
    [Header("Canvas UI References")]

    // Displays the level name
    public TMP_Text levelText;

    // Displays the number of moves
    public TMP_Text movesText;

    // Displays the game instructions
    public TMP_Text instructionsText;

    // References the victory panel and its text
    public GameObject winPanel;
    public TMP_Text winText;

    // References the buttons on the victory panel
    public Button playAgainButton;
    public Button level2Button;
    public Button backButton;

    // Stores the total number of moves
    private int moves = 0;

    // Checks whether the game has been won
    private bool gameWon = false;

    // Stores the boards created by the player
    private List<LightsOutBoard> boards =
        new List<LightsOutBoard>();

    // Runs once when the game starts
    void Start()
    {
        // Hides the victory panel at the beginning
        winPanel.SetActive(false);

        // Sets the starting UI text
        levelText.text = "LIGHTS OUT - LEVEL 1";
        movesText.text = "Moves: 0";
        instructionsText.text = "Left Click: Toggle Cross\nRight Click: Toggle Diagonals";

        // Connects the Play Again button
        playAgainButton.onClick.AddListener(RestartGame);

        // Connects the Level 2 button
        level2Button.onClick.AddListener(LoadLevel2);

        // Connects the Back to Main Menu button
        backButton.onClick.AddListener(BackToMainMenu);
    }

    // Updates the game every frame
    void Update()
    {
        // Stop checking for clicks if the player has already won.
        if (gameWon) return;

        // Check whether the player pressed the left or right mouse button.
        if (Input.GetMouseButtonDown(0) ||
            Input.GetMouseButtonDown(1))
        {
            // Ignore clicks when the player is interacting with the UI.
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            // Create a ray from the camera through the mouse position.
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Check whether the ray hits an object.
            if (Physics.Raycast(ray, out hit, 100f))
            {
                // Get the LightsOutTile script from the object clicked.
                LightsOutTile tile =
                    hit.collider.GetComponent<LightsOutTile>();

                // Make sure the clicked object is a valid puzzle tile.
                if (tile != null && tile.board != null)
                {
                    // LEFT CLICK: Toggle the selected tile and its cross neighbors.
                    if (Input.GetMouseButtonDown(0))
                    {
                        tile.board.ToggleCross(tile.row, tile.column);
                    }

                    // RIGHT CLICK: Toggle the four diagonal neighbors.
                    else if (Input.GetMouseButtonDown(1))
                    {
                        tile.board.ToggleDiagonal(tile.row, tile.column);
                    }

                    // Add one move to the move counter.
                    moves++;

                    // Update the move counter displayed on the screen.
                    movesText.text = "Moves: " + moves;

                    // Check whether the player has solved the board.
                    CheckWin(tile.board);
                }
            }
        }
    }

    // Adds a newly created board to the board list
    public void RegisterBoard(LightsOutBoard board)
    {
        boards.Add(board);
    }

    // Checks whether the selected board has been completed
    void CheckWin(LightsOutBoard board)
    {
        // Checks whether every tile on the board is OFF
        if (board.CheckWin())
        {
            // Marks the game as won
            gameWon = true;

            // Displays the victory panel
            winPanel.SetActive(true);

            // Changes the victory message
            winText.text = "You win!";
        }
    }

    // Restarts the current level
    public void RestartGame()
    {
        // Reloads the current scene
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    // Loads Level 2
    public void LoadLevel2()
    {
        SceneManager.LoadScene("Level2");
    }

    // Returns to the Main Menu
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}