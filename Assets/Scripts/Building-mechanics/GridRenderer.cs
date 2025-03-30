using UnityEngine;

public class GridRenderer : MonoBehaviour
{
    public int gridWidth = 20;
    public int gridHeight = 20;
    public float cellSize = 1f;
    public float gridHeightOffset = 0.1f;

    public Material gridMaterial;

    private LineRenderer[] gridLines;

    void Start()
    {
        DrawGrid();
    }

    void DrawGrid()
    {
        int totalLines = (gridWidth + 1) + (gridHeight + 1);
        gridLines = new LineRenderer[totalLines];

        for (int i = 0; i < gridLines.Length; i++)
        {
            GameObject lineObj = new GameObject($"GridLine_{i}");
            lineObj.transform.SetParent(transform);

            LineRenderer line = lineObj.AddComponent<LineRenderer>();
            line.material = gridMaterial;
            line.startWidth = 0.05f;
            line.endWidth = 0.05f;
            line.positionCount = 2;
            line.useWorldSpace = true;

            gridLines[i] = line;
        }

        int index = 0;
        for (int x = 0; x <= gridWidth; x++)
        {
            float xPos = x * cellSize;
            gridLines[index].SetPosition(0, new Vector3(xPos, gridHeightOffset, 0));
            gridLines[index].SetPosition(1, new Vector3(xPos, gridHeightOffset, gridHeight * cellSize));
            index++;
        }

        for (int z = 0; z <= gridHeight; z++)
        {
            float zPos = z * cellSize;
            gridLines[index].SetPosition(0, new Vector3(0, gridHeightOffset, zPos));
            gridLines[index].SetPosition(1, new Vector3(gridWidth * cellSize, gridHeightOffset, zPos));
            index++;
        }
    }
}
