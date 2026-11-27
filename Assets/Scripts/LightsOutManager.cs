using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LightsOutManager : MonoBehaviour
{
    [Header("Canvas UI References")]

    public TMP_Text levelText;
    public TMP_Text movesText;
    public TMP_Text instructionsText;

    public GameObject winPanel;
    public TMP_Text winText;
    public Button playAgainButton;
    public Button level2Button;
    public Button backButton;

    public GameObject tilePrefab;

    public int gridSize = 5;
    public float tileSpacing = 1.1f;

    private LightsOutTile[,] tiles;

    private int moves = 0;
    private bool gameWon = false;

    void Start()
    {
        CreateBoard();
        ShuffleBoard();

        // Hide victory screen
        winPanel.SetActive(false);

        // Set initial UI text
        levelText.text = "LIGHTS OUT - LEVEL 1";
        movesText.text = "Moves: 0";

        instructionsText.text = "Left Click: Toggle";

        // Connect Play Again button
        playAgainButton.onClick.AddListener(RestartGame);

        // Connect Level 2 button
        level2Button.onClick.AddListener(LoadLevel2);

        // Connect Back to Main Menu button
        backButton.onClick.AddListener(BackToMainMenu);
    }

    void UpdateUI()
    {
        movesText.text = "Moves: " + moves;
    }

    void Update()
    {
        if (gameWon)
            return;

        // Left Click: toggle a light and its neighbors
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;

            if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, 100f))
            {
                LightsOutTile tile =
                    hit.collider.GetComponent<LightsOutTile>();

                if (tile != null)
                {
                    ToggleCross(tile.row, tile.column);

                    moves++;

                    UpdateUI();

                    CheckWin();
                }
            }
        }
    }

    void CreateBoard()
    {
        tiles = new LightsOutTile[gridSize, gridSize];

        float offset = (gridSize - 1) * tileSpacing / 2f;

        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                Vector3 position = new Vector3(
                    col * tileSpacing - offset,
                    0,
                    row * tileSpacing - offset
                );

                GameObject newTile = Instantiate(
                    tilePrefab,
                    position,
                    Quaternion.identity
                );

                newTile.name = "Light_" + row + "_" + col;

                LightsOutTile tile =
                    newTile.GetComponent<LightsOutTile>();

                tile.Initialize(this, row, col);

                tiles[row, col] = tile;
            }
        }
    }

    void RaycastBoard(bool unused)
    {
        Camera cam = Camera.main;

        if (cam == null)
            return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            LightsOutTile tile =
                hit.collider.GetComponent<LightsOutTile>();

            if (tile != null)
            {
                ToggleCross(tile.row, tile.column);
                moves++;

                CheckWin();
            }
        }
    }

    void ToggleCell(int row, int col)
    {
        if (row < 0 || row >= gridSize ||
            col < 0 || col >= gridSize)
            return;

        tiles[row, col].Toggle();
    }

    void ToggleCross(int row, int col)
    {
        // Center tile
        ToggleCell(row, col);

        // Above
        ToggleCell(row - 1, col);

        // Below
        ToggleCell(row + 1, col);

        // Left
        ToggleCell(row, col - 1);

        // Right
        ToggleCell(row, col + 1);
    }

    void ShuffleBoard()
    {
        // Start from all lights OFF.
        // Apply random valid moves to create a solvable puzzle.

        for (int i = 0; i < 12; i++)
        {
            int randomRow = Random.Range(0, gridSize);
            int randomCol = Random.Range(0, gridSize);

            ToggleCross(randomRow, randomCol);
        }

        moves = 0;
    }

    void CheckWin()
    {
        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                if (tiles[row, col].IsOn())
                {
                    return;
                }
            }
        }

        // Player has won!
        gameWon = true;

        // Show Canvas victory panel
        winPanel.SetActive(true);

        // Update victory message
        winText.text = "You win!";
    }

    public void RestartGame()
    {
        // Hide the victory Canvas panel
        winPanel.SetActive(false);

        // Allow the player to play again
        gameWon = false;

        // Reset the move counter
        moves = 0;

        // Turn every tile OFF
        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                tiles[row, col].SetState(false);
            }
        }

        // Generate a new puzzle
        ShuffleBoard();

        // Update the move counter
        UpdateUI();
    }

    // Loads Level 2
    public void LoadLevel2()
    {
        SceneManager.LoadScene("Level2");
    }
    
    // Goes back to the main menu
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}