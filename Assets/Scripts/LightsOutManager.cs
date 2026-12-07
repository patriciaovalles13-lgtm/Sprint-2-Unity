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

    // Checks whether the bonus round is currently active
    private bool bonusRoundActive = false;

    // Stores the boards created by the player
    private List<LightsOutBoard> boards =
        new List<LightsOutBoard>();

    // References the bonus round panel
    public GameObject bonusRoundPanel;

    // Stores the remaining bonus round time.
    private float timeRemaining = 300f;

    // Displays the countdown timer.
    public TMP_Text timerText;

    // Runs once when the game starts
    void Start()
    {
        // Hide the timer during the regular round.
        timerText.gameObject.SetActive(false);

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

        // Hide the bonus round panel when Level 1 begins.
        bonusRoundPanel.SetActive(false);
    }

    // Updates the game every frame
    void Update()
    {
        // BONUS ROUND COUNTDOWN
        if (bonusRoundActive && !gameWon)
        {
            // Decrease the timer every second.
            timeRemaining -= Time.deltaTime;

            // Check whether the timer has reached zero.
            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                bonusRoundActive = false;
                gameWon = true;

                // Display the time's up message.
                winPanel.SetActive(true);
                winText.text = "Time's Up!";

                // Hide the timer when time runs out.
                timerText.gameObject.SetActive(false);
            }

            // Convert the remaining time into minutes and seconds. (math function)
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);

            // Display the countdown in MM:SS format.
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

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

    // Checks whether the player has completed the board.
    void CheckWin(LightsOutBoard board)
    {
        // Check whether all tiles are turned off.
        if (board.CheckWin())
        {
            // Stop the current game.
            gameWon = true;

            // Check whether this is the regular 5 x 5 board.
            if (board.GridSize == 5 && !bonusRoundActive)
            {
                // Show the bonus round panel.
                bonusRoundPanel.SetActive(true);

                // Keep the regular win panel hidden.
                winPanel.SetActive(false);
            }
            else
            {
                // Show the normal win panel.
                winPanel.SetActive(true);
                winText.text = "You win!";

                // Hide the timer if the bonus round was active.
                if (bonusRoundActive)
                {
                    timerText.gameObject.SetActive(false);

                    // Mark the bonus round as completed.
                    bonusRoundActive = false;
                }
            }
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

    // Starts the five-minute bonus round.
    public void StartBonusRound()
    {
        // Test for bugs
        Debug.Log("StartBonusRound called on: " + gameObject.name);

        Debug.Log("Timer Text assigned: " + (timerText != null));

        // Reset the timer to five minutes.
        timeRemaining = 300f;

        // Activate the bonus round.
        bonusRoundActive = true;

        // Reset the game won status.
        gameWon = false;

        // Reset the move counter.
        moves = 0;
        movesText.text = "Moves: 0";

        // Hide the bonus round menu.
        bonusRoundPanel.SetActive(false);

        // Show the timer during the bonus round.
        timerText.gameObject.SetActive(true);

        // Display the starting time.
        timerText.text = "05:00";
    }

    // Skips the bonus round and returns to the regular win panel.
    public void SkipBonusRound()
    {
        // Hide the bonus round panel.
        bonusRoundPanel.SetActive(false);

        // Show the regular win panel.
        winPanel.SetActive(true);

        // Display the regular victory message.
        winText.text = "You win!";
    }
}