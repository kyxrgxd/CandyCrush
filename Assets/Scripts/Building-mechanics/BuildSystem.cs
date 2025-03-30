using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class BuildSystem : MonoBehaviour
{
    public GameModes gameModes;
    public Tilemap tilemap;
    public Camera mainCamera;
    public Transform uiCanvas;

    public GameObject rotateButtonPrefab;
    public GameObject destroyButtonPrefab;

    private GameObject rotateButton;
    private GameObject destroyButton;

    public List<BuildingData> buildingsData;
    private BuildingData selectedBuildingData;
    private Dictionary<GameObject, BuildingData> objectsToBuildingData = new();

    private bool wasEditModeActive;
    private GameObject selectedObject;

    public Dictionary<GameObject, List<Vector2Int>> builtObjects = new();
    private Dictionary<GameObject, List<Vector2Int>> ghostObjects = new();

    private readonly float defaultBuildingHeight = 1f;

    public GameObject hubPrefab;

    void Start()
    {
        SelectBuildingData(0);

        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("Main camera not found");
        }
        
        float hubX = mainCamera.transform.position.x + 0.5f;
        float hubZ = mainCamera.transform.position.z + 0.5f;

        GameObject hub = Instantiate(hubPrefab,
            new Vector3(hubX, defaultBuildingHeight, hubZ),
            Quaternion.identity);
        hub.tag = "Hub";
        List<Vector2Int> hubCells = GetObjectCells(new Vector2(hubX, hubZ));
        builtObjects.Add(hub, hubCells);
    }

    void Update()
    {
        if (gameModes != null)
        {
            bool isEditMode = gameModes.GetCurrentMode();

            if (wasEditModeActive && !isEditMode)
            {
                CancelAllGhosts();
            }

            wasEditModeActive = isEditMode;
        }
    }

    private void LateUpdate()
    {
        if (selectedObject == null) return;

        Vector3 worldPosition = selectedObject.transform.position;
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);

        RectTransform canvasRectTransform = uiCanvas.GetComponent<RectTransform>();

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRectTransform,
                screenPosition,
                mainCamera,
                out Vector2 uiPosition))
        {
            Debug.LogWarning("Cannot update button positions");
            return;
        }

        if (destroyButton != null)
        {
            RectTransform destroyButtonRect = destroyButton.GetComponent<RectTransform>();
            if (GetRotatableProperty(selectedObject))
            {
                destroyButtonRect.anchoredPosition = uiPosition + new Vector2(100, 100);
            }
            else
            {
                destroyButtonRect.anchoredPosition = uiPosition + new Vector2(0, 100);
            }
        }

        if (rotateButton != null)
        {
            RectTransform rotateButtonRect = rotateButton.GetComponent<RectTransform>();
            rotateButtonRect.anchoredPosition = uiPosition + new Vector2(-100, 100);
        }
    }

    public void HandleClick(Vector3 clickWorldPosition)
    {
        if (clickWorldPosition == null) return;

        GameObject clickedObject = GetObjectFromPosition(
            new Vector2(clickWorldPosition.x, clickWorldPosition.z));

        if (clickedObject != null && clickedObject.CompareTag("Hub"))
        {
            DeselectObject();
        }

        if (clickedObject != null && !clickedObject.CompareTag("Bush")) // click on existing object
        {
            SelectObject(clickedObject);
        }
        else if (wasEditModeActive) // click on empty space with edit mode active
        {
            Vector2 buildingCenter = GetBuildingCenter(clickWorldPosition);

            if (CanPlaceObject(buildingCenter))
            {
                PlaceGhost(buildingCenter);
            }
        }
        else // click on empty space with edit mode inactive
        {
            DeselectObject();
        }
    }

    private void SelectBuildingData(int buildingDataIndex)
    {
        ConfirmAllGhosts();

        if (buildingsData == null || buildingDataIndex < 0 || buildingDataIndex >= buildingsData.Count)
        {
            Debug.LogError("Invalid building index selected.");
            return;
        }

        selectedBuildingData = buildingsData[buildingDataIndex];
    }

    public void SelectBuildingData(BuildingData buildingData)
    {
        ConfirmAllGhosts();

        if (buildingsData == null || buildingData == null)
        {
            Debug.LogError("Invalid building data selected.");
            return;
        }

        selectedBuildingData = buildingData;
    }

    private Vector2 GetBuildingCenter(Vector3 exactClickPosition)
    {
        Vector2 buildingCenter = new Vector2();

        if (selectedBuildingData.size.x % 2 == 0) // building width is even
        {
            // building width center is between two cells
            buildingCenter.x = Mathf.Round(exactClickPosition.x);
        }
        else // building width is odd
        {
            // building width center is in the center of the cell
            Vector3Int cellPosition = tilemap.WorldToCell(exactClickPosition);
            Vector3 cellCenterWorld = tilemap.GetCellCenterWorld(cellPosition);

            buildingCenter.x = cellCenterWorld.x;
        }

        if (selectedBuildingData.size.y % 2 == 0) // building height is even
        {
            // building center z is between two cells
            buildingCenter.y = Mathf.Round(exactClickPosition.z);
        }
        else // building height is odd
        {
            // building height center is in the center of the cell
            Vector3Int cellPosition = tilemap.WorldToCell(exactClickPosition);
            Vector3 cellCenterWorld = tilemap.GetCellCenterWorld(cellPosition);

            buildingCenter.y = cellCenterWorld.z;
        }

        return buildingCenter;
    }

    bool CanPlaceObject(Vector2 buildingCenter)
    {
        if (selectedBuildingData == null) return false;

        List<Vector2Int> buildingCells = GetObjectCells(buildingCenter);

        foreach (var cell in buildingCells)
        {
            Vector2Int cellPosition = new Vector2Int(cell.x, cell.y);
            List<Vector2Int> builtCells = builtObjects.Values.SelectMany(list => list).ToList();
            List<Vector2Int> ghostCells = ghostObjects.Values.SelectMany(list => list).ToList();

            if (builtCells.Contains(cellPosition) || ghostCells.Contains(cellPosition))
            {
                Debug.Log("Cannot place object: cell is occupied.");
                return false;
            }
        }

        return true;
    }

    void PlaceGhost(Vector2 buildingCenter)
    {
        if (selectedBuildingData == null) return;

        Vector3 toBuildPosition = new Vector3(buildingCenter.x, defaultBuildingHeight, buildingCenter.y);
        GameObject ghost = Instantiate(selectedBuildingData.ghostPrefab, toBuildPosition, Quaternion.identity);
        ghostObjects.Add(ghost, GetObjectCells(buildingCenter));

        objectsToBuildingData.Add(ghost, selectedBuildingData);

        DeselectObject();
        SelectObject(ghost);

        gameModes.ShowConfirmCancelButtons();
    }

    public GameObject GetObjectFromPosition(Vector2 position)
    {
        float rayStartHeight = defaultBuildingHeight + 1f;
        Vector3 rayOrigin = new Vector3(position.x, rayStartHeight, position.y);
        Ray ray = new Ray(rayOrigin, Vector3.down);
        RaycastHit hit;

        if (!Physics.Raycast(ray, out hit)) return null;

        return hit.collider.gameObject;
    }

    List<Vector2Int> GetObjectCells(Vector2 buildingCenter)
    {
        List<Vector2Int> objectCells = new List<Vector2Int>();
        int buildingWidth = selectedBuildingData.size.x;
        int buildingHeight = selectedBuildingData.size.y;

        float centerX = buildingCenter.x;
        float centerZ = buildingCenter.y;

        float topLeftX = centerX - (buildingWidth / 2f);
        float topLeftZ = centerZ - (buildingHeight / 2f);

        int startX = Mathf.FloorToInt(topLeftX);
        int startZ = Mathf.FloorToInt(topLeftZ);

        for (int x = startX; x < startX + buildingWidth; x++)
        {
            for (int z = startZ; z < startZ + buildingHeight; z++)
            {
                objectCells.Add(new Vector2Int(x, z));
            }
        }

        return objectCells;
    }

    private void RemoveBushesOnBuildingArea(List<Vector2Int> buildingCells)
    {
        foreach (var cell in buildingCells)
        {
            Vector3Int cellPosition = new Vector3Int(cell.x, cell.y, 0);
            Vector3 worldPosition = tilemap.CellToWorld(cellPosition);

            Collider[] colliders = Physics
                .OverlapSphere(new Vector3(worldPosition.x, 0.8f, worldPosition.z), 0.5f);

            foreach (var collider in colliders)
            {
                if (collider.CompareTag("Bush"))
                {
                    Destroy(collider.gameObject);
                }
            }
        }
    }

    public void ConfirmAllGhosts()
    {
        if (selectedObject != null && ghostObjects.ContainsKey(selectedObject))
        {
            DeselectObject();
        }

        foreach (var ghostElement in ghostObjects)
        {
            GameObject ghostObject = ghostElement.Key;
            List<Vector2Int> ghostCells = ghostElement.Value;

            RemoveBushesOnBuildingArea(ghostCells);

            // save rotation of ghost object
            Quaternion ghostRotation = ghostObject.transform.rotation;

            // build real object
            Vector3 ghostPosition = ghostObject.transform.position;
            GameObject builtObject =
                Instantiate(selectedBuildingData.buildingPrefab, ghostPosition, ghostRotation);
            builtObjects.Add(builtObject, ghostCells);

            objectsToBuildingData.Add(builtObject, selectedBuildingData);

            // remove ghost object
            Destroy(ghostObject);
            objectsToBuildingData.Remove(ghostObject);
        }

        gameModes.HideConfirmCancelButtons();

        ghostObjects.Clear();
    }

    public void CancelAllGhosts()
    {
        if (selectedObject != null && ghostObjects.ContainsKey(selectedObject))
        {
            DeselectObject();
        }

        foreach (var ghostObject in ghostObjects.Keys.ToList())
        {
            DestroyBuilding(ghostObject);
        }
    }

    void SelectObject(GameObject obj)
    {
        selectedObject = obj;
        ShowEditButtons();
    }

    private void DeselectObject()
    {
        selectedObject = null;
        DestroyEditButtons();
    }

    private void DestroyEditButtons()
    {
        if (rotateButton != null) Destroy(rotateButton);
        if (destroyButton != null) Destroy(destroyButton);
    }

    private void ShowEditButtons()
    {
        DestroyEditButtons();

        Vector3 worldPosition = selectedObject.transform.position;
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);
        RectTransform canvasRectTransform = uiCanvas.GetComponent<RectTransform>();

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRectTransform,
                screenPosition,
                mainCamera,
                out Vector2 uiPosition))
        {
            Debug.LogError("Cannot convert world position to UI position for edit buttons");
            return;
        }

        if (GetRotatableProperty(selectedObject))
        {
            rotateButton = Instantiate(rotateButtonPrefab, uiCanvas);
            destroyButton = Instantiate(destroyButtonPrefab, uiCanvas);

            RectTransform rotateButtonRect = rotateButton.GetComponent<RectTransform>();
            RectTransform destroyButtonRect = destroyButton.GetComponent<RectTransform>();

            rotateButtonRect.anchoredPosition = uiPosition + new Vector2(-100, 100);
            destroyButtonRect.anchoredPosition = uiPosition + new Vector2(100, 100);

            Button rotateBtn = rotateButton.GetComponent<Button>();
            Button deleteBtn = destroyButton.GetComponent<Button>();

            rotateBtn.onClick.AddListener(() => RotateBuilding(selectedObject));
            deleteBtn.onClick.AddListener(() => DestroyBuilding(selectedObject));
        }
        else
        {
            destroyButton = Instantiate(destroyButtonPrefab, uiCanvas);
            RectTransform destroyButtonRect = destroyButton.GetComponent<RectTransform>();
            destroyButtonRect.anchoredPosition = uiPosition + new Vector2(0, 100);
            Button deleteBtn = destroyButton.GetComponent<Button>();
            deleteBtn.onClick.AddListener(() => DestroyBuilding(selectedObject));
        }
    }

    private bool GetRotatableProperty(GameObject forObject)
    {
        bool isRotatable = false;

        if (forObject != null)
        {
            BuildingData buildingData = objectsToBuildingData[forObject];
            if (buildingData != null)
            {
                isRotatable = buildingData.isRotatable;
            }
        }

        return isRotatable;
    }

    private void RotateBuilding(GameObject buildingToRotate)
    {
        Building building = buildingToRotate.GetComponentInChildren<Building>();
        if (building != null)
        {
            building.RotateBuilding();
        }
        else
        {
            Debug.LogError("Building component not found on object");
        }
    }

    private void DestroyBuilding(GameObject buildingToDestroy)
    {
        if (buildingToDestroy == null) return;

        if (selectedObject == buildingToDestroy)
        {
            DeselectObject();
        }

        Building building = buildingToDestroy.GetComponentInChildren<Building>();
        if (building != null)
        {
            building.DestroyBuilding();
        }
        else
        {
            Debug.LogError("Building component not found on object");
        }

        if (builtObjects.ContainsKey(buildingToDestroy))
        {
            builtObjects.Remove(buildingToDestroy);
            objectsToBuildingData.Remove(buildingToDestroy);
        }
        else if (ghostObjects.ContainsKey(buildingToDestroy))
        {
            ghostObjects.Remove(buildingToDestroy);
            objectsToBuildingData.Remove(buildingToDestroy);

            if (ghostObjects.Count == 0)
            {
                gameModes.HideConfirmCancelButtons();
            }
        }
        else
        {
            Debug.Log("Selected object is not in built or ghost objects list. Cannot destroy");
        }
    }

    private Dictionary<string, Vector2> GetObjectDirections(GameObject forObject)
    {
        if (forObject == null) return null;
        if (forObject.transform == null) return null;

        Vector2 forwardDir;
        Vector2 leftDir;
        Vector2 rightDir;
        Vector2 backwardDir;

        float rotationY = forObject.transform.rotation.eulerAngles.y;
        switch (rotationY)
        {
            case 0f:
                forwardDir = Vector2.up;
                leftDir = Vector2.left;
                rightDir = Vector2.right;
                backwardDir = Vector2.down;
                break;
            case 90f:
                forwardDir = Vector2.right;
                leftDir = Vector2.up;
                rightDir = Vector2.down;
                backwardDir = Vector2.left;
                break;
            case 180f:
                forwardDir = Vector2.down;
                leftDir = Vector2.right;
                rightDir = Vector2.left;
                backwardDir = Vector2.up;
                break;
            case 270f:
                forwardDir = Vector2.left;
                leftDir = Vector2.down;
                rightDir = Vector2.up;
                backwardDir = Vector2.right;
                break;
            default:
                return null;
        }

        return new Dictionary<string, Vector2>
        {
            { "forward", forwardDir },
            { "left", leftDir },
            { "right", rightDir },
            { "backward", backwardDir }
        };
    }

    public GameObject GetObjectForward(GameObject fromObject, float offset = 1f)
    {
        if (fromObject == null) return null;

        Dictionary<string, Vector2> directions = GetObjectDirections(fromObject);
        if (directions == null) return null;

        Vector2 forwardDir = directions["forward"];

        Vector2 forwardPosition = new Vector2(fromObject.transform.position.x,
            fromObject.transform.position.z) + forwardDir * offset;

        return GetObjectFromPosition(forwardPosition);
    }

    public GameObject GetObjectLeft(GameObject fromObject, float offset = 1f)
    {
        if (fromObject == null) return null;

        Dictionary<string, Vector2> directions = GetObjectDirections(fromObject);
        if (directions == null) return null;

        Vector2 leftDir = directions["left"];

        Vector2 leftPosition = new Vector2(fromObject.transform.position.x,
            fromObject.transform.position.z) + leftDir * offset;

        return GetObjectFromPosition(leftPosition);
    }

    public GameObject GetObjectRight(GameObject fromObject, float offset = 1f)
    {
        if (fromObject == null) return null;

        Dictionary<string, Vector2> directions = GetObjectDirections(fromObject);
        if (directions == null) return null;

        Vector2 rightDir = directions["right"];

        Vector2 rightPosition = new Vector2(fromObject.transform.position.x,
            fromObject.transform.position.z) + rightDir * offset;

        return GetObjectFromPosition(rightPosition);
    }

    public GameObject GetObjectBackward(GameObject fromObject, float offset = 1f)
    {
        if (fromObject == null) return null;

        Dictionary<string, Vector2> directions = GetObjectDirections(fromObject);
        if (directions == null) return null;

        Vector2 backwardDir = directions["backward"];

        Vector2 backwardPosition = new Vector2(fromObject.transform.position.x,
            fromObject.transform.position.z) + backwardDir * offset;

        return GetObjectFromPosition(backwardPosition);
    }
}