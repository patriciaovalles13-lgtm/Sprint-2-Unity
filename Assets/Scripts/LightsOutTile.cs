using UnityEngine;

public class LightsOutTile : MonoBehaviour
{
    // Stores the tile's row and column in the board
    public int row;
    public int column;

    // Keeps track of which board this tile belongs to
    public LightsOutBoard board;

    // Controls how quickly the tile changes color
    public float colorSpeed = 5f;

    // Tracks whether the light is ON or OFF
    private bool isOn = false;

    // Gets the tile's Renderer so we can change its color
    private Renderer tileRenderer;

    // Stores the color the tile is changing toward
    private Color targetColor;

    // Initializes the tile when it is created
    public void Initialize(
        LightsOutBoard owningBoard,
        int tileRow,
        int tileColumn)
    {
        // Connects this tile to its board
        board = owningBoard;

        // Stores the tile's position in the grid
        row = tileRow;
        column = tileColumn;

        // Gets the Renderer component
        tileRenderer = GetComponent<Renderer>();

        // Starts the tile in the OFF state
        SetState(false);
    }

    // Updates the tile's color every frame
    void Update()
    {
        if (tileRenderer != null)
        {
            // Smoothly changes the tile to its target color (math function)
            tileRenderer.material.color = Color.Lerp(
                tileRenderer.material.color,
                targetColor,
                colorSpeed * Time.deltaTime
            );
        }
    }

    // Changes the tile to either ON or OFF
    public void SetState(bool state)
    {
        isOn = state;

        // Yellow means the light is ON
        if (isOn)
        {
            targetColor = Color.yellow;
        }
        // Dark blue/black means the light is OFF
        else
        {
            targetColor = new Color(0.12f, 0.15f, 0.22f);
        }
    }

    // Switches the tile to the opposite state
    public void Toggle()
    {
        SetState(!isOn);
    }

    // Returns whether the tile is currently ON
    public bool IsOn()
    {
        return isOn;
    }
}