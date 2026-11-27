using UnityEngine;

public class LightsOutTile : MonoBehaviour
{
    public int row;
    public int column;

    public float colorSpeed = 5f;

    private bool isOn = false;

    private Renderer tileRenderer;

    private Color targetColor;

    public void Initialize(
        LightsOutManager manager,
        int tileRow,
        int tileColumn)
    {
        row = tileRow;
        column = tileColumn;

        tileRenderer = GetComponent<Renderer>();

        SetState(false);
    }

    void Update()
    {
        if (tileRenderer != null)
        {
            tileRenderer.material.color = Color.Lerp(
                tileRenderer.material.color,
                targetColor,
                colorSpeed * Time.deltaTime
            );
        }
    }

    public void SetState(bool state)
    {
        isOn = state;

        if (isOn)
        {
            targetColor = Color.yellow;
        }
        else
        {
            targetColor = new Color(0.12f, 0.15f, 0.22f);
        }
    }

    public void Toggle()
    {
        isOn = !isOn;

        SetState(isOn);
    }

    public bool IsOn()
    {
        return isOn;
    }
}