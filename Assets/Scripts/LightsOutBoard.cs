using UnityEngine;

public class LightsOutBoard : MonoBehaviour
{
    // Prefab used to create the individual light tiles
    public GameObject tilePrefab;

    // Controls the distance between each tile
    public float tileSpacing = 1.1f;

    // Stores the selected grid size
    private int gridSize;

    // Allows other scripts to read the board size.
    public int GridSize
    {
        get { return gridSize; }
    }

    // Stores all the tiles in a two-dimensional array
    private LightsOutTile[,] tiles;

    // Creates the board using the selected grid size
    public void CreateBoard(int size)
    {
        // Sets the grid size selected by the player
        gridSize = size;

        // Creates an array to store all the tiles
        tiles = new LightsOutTile[gridSize, gridSize];

        // Calculates the offset to center the board
        float offset = (gridSize - 1) * tileSpacing / 2f;

        // Loops through every row
        for (int row = 0; row < gridSize; row++)
        {
            // Loops through every column
            for (int col = 0; col < gridSize; col++)
            {
                // Calculates where the tile should be placed (math function)
                Vector3 position = transform.position + new Vector3(
                    col * tileSpacing - offset,
                    0,
                    row * tileSpacing - offset
                );

                // Creates a new tile at the calculated position
                GameObject newTile = Instantiate(
                    tilePrefab,
                    position,
                    Quaternion.identity,
                    transform
                );

                // Gives the tile a name based on its row and column
                newTile.name = "Light_" + row + "_" + col;

                // Gets the LightsOutTile script from the new tile
                LightsOutTile tile =
                    newTile.GetComponent<LightsOutTile>();

                // Initializes the tile with its board and position
                tile.Initialize(this, row, col);

                // Stores the tile inside the array
                tiles[row, col] = tile;
            }
        }

        // Randomizes the starting lights
        ShuffleBoard();
    }

    // Changes the state of one tile
    public void ToggleCell(int row, int col)
    {
        // Makes sure the selected position is inside the board
        if (row < 0 || row >= gridSize ||
            col < 0 || col >= gridSize)
        {
            return;
        }

        // Toggles the selected tile
        tiles[row, col].Toggle();
    }

    // Toggles the selected tile and its adjacent neighbors
    public void ToggleCross(int row, int col)
    {
        // Center tile
        ToggleCell(row, col);

        // Tile above
        ToggleCell(row - 1, col);

        // Tile below
        ToggleCell(row + 1, col);

        // Tile to the left
        ToggleCell(row, col - 1);

        // Tile to the right
        ToggleCell(row, col + 1);
    }

    // Right-click mechanic: toggles the four diagonal neighbors.
    public void ToggleDiagonal(int row, int col)
    {
        // Top-left diagonal
        ToggleCell(row - 1, col - 1);

        // Top-right diagonal
        ToggleCell(row - 1, col + 1);

        // Bottom-left diagonal
        ToggleCell(row + 1, col - 1); 

        // Bottom-right diagonal
        ToggleCell(row + 1, col + 1); 
    }

    // Randomizes the board by making random valid moves
    void ShuffleBoard()
    {
        // Repeats the random move 12 times
        for (int i = 0; i < 12; i++)
        {
            // Chooses a random row (math function)
            int randomRow = Random.Range(0, gridSize);

            // Chooses a random column (math function)
            int randomCol = Random.Range(0, gridSize);

            // Toggles the selected tile and its neighbors
            ToggleCross(randomRow, randomCol);
        }
    }

    // Checks whether all tiles are OFF
    public bool CheckWin()
    {
        // Loops through every row
        for (int row = 0; row < gridSize; row++)
        {
            // Loops through every column
            for (int col = 0; col < gridSize; col++)
            {
                // If any tile is ON, the player has not won
                if (tiles[row, col].IsOn())
                {
                    return false;
                }
            }
        }

        // All tiles are OFF, so the player has won
        return true;
    }
}