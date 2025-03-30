using UnityEngine;
using UnityEngine.Tilemaps;

public class TilesFiller : MonoBehaviour
{
    public Tilemap tilemap;
    public TileBase tileToFill;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("Cannot find main camera");
            return;
        }
        
        UpdateVisibleTiles();
    }

    void Update()
    {
        UpdateVisibleTiles();
    }

    void UpdateVisibleTiles()
    {
        Bounds visibleBounds = GetVisibleBounds();

        Vector3Int minCell = tilemap.WorldToCell(visibleBounds.min);
        Vector3Int maxCell = tilemap.WorldToCell(visibleBounds.max);

        FillVisibleArea(minCell, maxCell);
        RemoveInvisibleTiles(minCell, maxCell);
    }

    Bounds GetVisibleBounds()
    {
        Vector3 bottomLeft =
            mainCamera.ScreenToWorldPoint(new Vector3(0, 0,
                mainCamera.transform.position.y - tilemap.transform.position.y));
        Vector3 topRight = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height,
            mainCamera.transform.position.y - tilemap.transform.position.y));

        return new Bounds
        {
            min = new Vector3(bottomLeft.x, 0, bottomLeft.z),
            max = new Vector3(topRight.x, 0, topRight.z)
        };
    }

    void FillVisibleArea(Vector3Int minCell, Vector3Int maxCell)
    {
        for (int x = minCell.x; x <= maxCell.x; x++)
        {
            for (int y = minCell.y; y <= maxCell.y; y++)
            {
                Vector3Int tilePosition = new Vector3Int(x, y, 0);
                if (tilemap.HasTile(tilePosition)) continue;
                tilemap.SetTile(tilePosition, tileToFill);
            }
        }
    }

    void RemoveInvisibleTiles(Vector3Int minCell, Vector3Int maxCell)
    {
        BoundsInt bounds = tilemap.cellBounds;

        foreach (var pos in bounds.allPositionsWithin)
        {
            if (pos.x < minCell.x || pos.x > maxCell.x || pos.y < minCell.y || pos.y > maxCell.y)
            {
                tilemap.SetTile(pos, null);
            }
        }
    }
}