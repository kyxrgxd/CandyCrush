using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Conveyor : Building, IItemHandler
{
    private BuildSystem buildSystem;

    public List<Transform> itemPositions = new();
    private GameObject[] itemsOnConveyor;

    public Sprite StraightConveyorSprite;
    public Sprite CurvedConveyorRightSprite;
    public Sprite CurvedConveyorLeftSprite;

    public Conveyor nextConveyor;
    public List<Conveyor> previousConveyors;

    public ConveyorDirection currentDirection;

    public const float defaultItemsHeight = 2f;
    public float conveyorDelay = 0.1f; // Time between cell updates

    public Hub animationReference;

    private void Start()
    {
        base.Start();
        LoadAnimationFrames("Animations/Conveyor");
        SetAnimationReference();
        SetBuildSystem();

        previousConveyors = new();

        GameTime.Instance.StartTickCoroutine(this, ConveyorCycle());

        StartAnimation();

        BendConveyor();
        InitializeItemPositions();

        itemsOnConveyor = new GameObject[itemPositions.Count]; 
    }

    private void SetAnimationReference()
    {
        if (animationReference == null)
        {
            GameObject hubObject = GameObject.Find("Hub(Clone)");
            if (hubObject == null)
            {
                Debug.LogError("Hub not found!");
                return;
            }

            animationReference = hubObject.GetComponent<Hub>();
            if (animationReference == null)
            {
                Debug.LogError("Hub component not found!");
            }
        }
        SetAnimationFrame(animationReference.GetCurrentFrame());
    }

    private void SetBuildSystem()
    {
        GameObject buildSystem = GameObject.Find("BuildSystem");
        if (buildSystem == null)
        {
            Debug.LogError("BuildSystem not found!");
            return;
        }

        this.buildSystem = buildSystem.GetComponent<BuildSystem>();
        if (this.buildSystem == null)
        {
            Debug.LogError("BuildSystem component not found!");
        }
    }

    private void Update()
    {
        base.Update();

        if (!HasSpace() && isAnimating)
        {
            StopAnimation();
        }
    }

    public bool HasSpace()
    {
        foreach (var item in itemsOnConveyor)
        {
            if (item == null)
            {
                return true;
            }
        }

        return false;
    }

    public GameObject GetItemAtPosition(int index)
    {
        if (index < 0 || index >= itemsOnConveyor.Length) return null;

        return itemsOnConveyor[index];
    }

    public bool AcceptItem(GameObject item)
    {
        if (itemsOnConveyor == null) itemsOnConveyor = new GameObject[itemPositions.Count];
        
        for (int i = 0; i < itemsOnConveyor.Length; i++)
        {
            if (GetItemAtPosition(i) == null)
            {
                itemsOnConveyor[i] = item;
                StartCoroutine(MoveItemSmoothly(item, itemPositions[i].position));
                return true;
            }
        }

        return false;
    }

    // Roll the item from the next conveyor to this one. If there is no space, return false
    public bool RollItem(GameObject item)
    {
        if (GetItemAtPosition(0) != null) return false;

        StartCoroutine(WaitForPositionMatch(item, itemPositions[0].position));
        return true;
    }

    private IEnumerator WaitForPositionMatch(GameObject item, Vector3 targetPosition)
    {
        if (item == null) yield break;

        yield return MoveItemSmoothly(item, targetPosition);

        if (item != null && Vector3.Distance(item.transform.position, targetPosition) <= 0.01f)
        {
            itemsOnConveyor[0] = item;
        }
    }

    public GameObject GetItem()
    {
        for (int i = itemsOnConveyor.Length - 1; i >= 0; i--)
        {
            GameObject item = GetItemAtPosition(i);
            if (item != null)
            {
                itemsOnConveyor[i] = null;
                return item;
            }
        }

        return null;
    }

    private void MoveItems()
    {
        GameObject itemToMove = GetItemAtPosition(itemsOnConveyor.Length - 1);
        if (itemToMove != null)
        {
            FindNextConveyor();

            if (nextConveyor != null)
            {
                bool readyToMove = nextConveyor.RollItem(itemToMove);
                if (readyToMove)
                {
                    itemsOnConveyor[itemsOnConveyor.Length - 1] = null;
                }
            }
        }

        for (int i = itemsOnConveyor.Length - 2; i >= 0; i--)
        {
            if (itemsOnConveyor[i] == null) continue; // if there is no item to move, skip
            if (itemsOnConveyor[i + 1] != null) continue; // if the next position is occupied, skip
            itemsOnConveyor[i + 1] = itemsOnConveyor[i];
            itemsOnConveyor[i] = null;
            StartCoroutine(MoveItemSmoothly(itemsOnConveyor[i + 1], itemPositions[i + 1].position));
        }

        if (HasSpace() && !isAnimating)
        {
            SetAnimationFrame(animationReference.GetCurrentFrame());
            StartAnimation();
        }
    }

    private void FindNextConveyor()
    {
        GameObject nextObject = buildSystem.GetObjectForward(gameObject);
        if (nextObject == null)
        {
            nextConveyor = null;
            return;
        }

        Conveyor foundNextConveyor = nextObject.GetComponent<Conveyor>();
        if (foundNextConveyor == null)
        {
            nextConveyor = null;
            return;
        }

        nextConveyor = foundNextConveyor;
    }

    private void FindPreviousConveyor()
    {
        previousConveyors.Clear();
        Vector3 currentPosition = transform.position;

        List<GameObject> potentialNeighbors = new()
        {
            buildSystem.GetObjectBackward(gameObject),
            buildSystem.GetObjectRight(gameObject),
            buildSystem.GetObjectLeft(gameObject),
            buildSystem.GetObjectForward(gameObject)
        };

        foreach (var neighbor in potentialNeighbors)
        {
            if (neighbor == null) continue;

            Conveyor conveyor = neighbor.GetComponent<Conveyor>();
            if (conveyor == null) continue;

            Vector3 neighborPosition = neighbor.transform.position;
            Vector3 directionToNeighbor = (neighborPosition - currentPosition).normalized;

            Vector3 neighborForward = conveyor.transform.forward.normalized;

            if (Vector3.Dot(directionToNeighbor, -neighborForward) > 0.95f
                && Vector3.Distance(neighborPosition, currentPosition) < 1.1f)
            {
                previousConveyors.Add(conveyor);
            }
        }
    }


    private IEnumerator MoveItemSmoothly(GameObject item, Vector3 targetPosition)
    {
        if (item == null) yield break;

        Vector3 startPosition = item.transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < conveyorDelay)
        {
            float t = elapsedTime / conveyorDelay;
            item.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        item.transform.position = targetPosition;
    }

    private void UpdateItemPositions()
    {
        for (int i = 0; i < itemsOnConveyor.Length; i++)
        {
            if (itemsOnConveyor[i] != null)
            {
                StartCoroutine(MoveItemSmoothly(itemsOnConveyor[i], itemPositions[i].position));
            }
        }
    }

    private IEnumerator ConveyorCycle()
    {
        while (true)
        {
            yield return new WaitForSeconds(conveyorDelay);
            MoveItems();
        }
    }

    public void InitializeItemPositions()
    {
        itemPositions.Clear();

        float spacing = 0.25f;
        int maxItems = 4;
        float cellSize = 1f;

        Vector3 center = transform.position;
        int currentRotation = Mathf.RoundToInt(transform.rotation.eulerAngles.y) % 360;

        if (currentDirection == ConveyorDirection.Forward)
        {
            Vector3 direction = transform.forward;

            for (int i = 0; i < maxItems; i++)
            {
                Vector3 itemPosition = center + (direction * (spacing * i - (spacing * (maxItems - 1)) / 2));
                itemPosition.y = defaultItemsHeight;

                AddItemPosition(itemPosition, i);
            }

            return;
        }

        Vector3 entryPoint = Vector3.zero;
        Vector3 exitPoint = Vector3.zero;

        if (currentDirection == ConveyorDirection.Right)
        {
            switch (currentRotation)
            {
                case 0:
                    entryPoint = center + new Vector3(0.375f, 0, 0);
                    exitPoint = center + new Vector3(0, 0, 0.375f);
                    break;
                case 90:
                    entryPoint = center - new Vector3(0, 0, 0.375f);
                    exitPoint = center + new Vector3(0.375f, 0, 0);
                    break;
                case 180:
                    entryPoint = center - new Vector3(0.375f, 0, 0);
                    exitPoint = center - new Vector3(0, 0, 0.375f);
                    break;
                case 270:
                    entryPoint = center + new Vector3(0, 0, 0.375f);
                    exitPoint = center - new Vector3(0.375f, 0, 0);
                    break;
            }

            entryPoint.y = defaultItemsHeight;
            exitPoint.y = defaultItemsHeight;
        }
        else if (currentDirection == ConveyorDirection.Left)
        {
            switch (currentRotation)
            {
                case 0:
                    entryPoint = center - new Vector3(0.375f, 0, 0);
                    exitPoint = center + new Vector3(0, 0, 0.375f);
                    break;
                case 90:
                    entryPoint = center + new Vector3(0, 0, 0.375f);
                    exitPoint = center + new Vector3(0.375f, 0, 0);
                    break;
                case 180:
                    entryPoint = center + new Vector3(0.375f, 0, 0);
                    exitPoint = center - new Vector3(0, 0, 0.375f);
                    break;
                case 270:
                    entryPoint = center - new Vector3(0, 0, 0.375f);
                    exitPoint = center - new Vector3(0.375f, 0, 0);
                    break;
            }

            entryPoint.y = defaultItemsHeight;
            exitPoint.y = defaultItemsHeight;
        }

        Vector3[] allPoints = CalculateIntermediatePoints(entryPoint, exitPoint);

        AddItemPosition(allPoints[0], 0);
        AddItemPosition(allPoints[1], 1);
        AddItemPosition(allPoints[2], 2);
        AddItemPosition(allPoints[3], 3);
    }

    private Vector3[] CalculateIntermediatePoints(Vector3 startPoint, Vector3 endPoint)
    {
        Vector3 difference = endPoint - startPoint;

        Vector3 step = difference / 3f;

        Vector3 firstIntermediate = startPoint + step;
        Vector3 secondIntermediate = startPoint + (step * 2);

        return new Vector3[] { startPoint, firstIntermediate, secondIntermediate, endPoint };
    }

    private void AddItemPosition(Vector3 position, int index)
    {
        GameObject positionMarker = new GameObject($"ItemPosition_{index}");
        positionMarker.transform.position = position;
        positionMarker.transform.parent = transform;
        itemPositions.Add(positionMarker.transform);
    }

    private void BendConveyor()
    {
        FindPreviousConveyor();

        if (previousConveyors.Count == 0 || previousConveyors.Count > 1)
        {
            objectRenderer.sprite = StraightConveyorSprite;
            LoadAnimationFrames("Animations/Conveyor");
            currentDirection = ConveyorDirection.Forward;
            SetAnimationFrame(animationReference.GetCurrentFrame());
            return;
        }

        Conveyor previousConveyor = previousConveyors[0];

        int currentRotationDegrees = Mathf.RoundToInt(transform.rotation.eulerAngles.y) % 360;
        int previousRotationDegrees = Mathf.RoundToInt(previousConveyor.transform.rotation.eulerAngles.y) % 360;

        int rotationDifference = (currentRotationDegrees - previousRotationDegrees + 360) % 360;

        if (rotationDifference == 0 || rotationDifference == 180)
        {
            objectRenderer.sprite = StraightConveyorSprite;
            LoadAnimationFrames("Animations/Conveyor");
            currentDirection = ConveyorDirection.Forward;
        }
        else if (rotationDifference == 90)
        {
            objectRenderer.sprite = CurvedConveyorRightSprite;
            LoadAnimationFrames("Animations/CurvedConveyorRight");
            currentDirection = ConveyorDirection.Right;
        }
        else if (rotationDifference == 270)
        {
            objectRenderer.sprite = CurvedConveyorLeftSprite;
            LoadAnimationFrames("Animations/CurvedConveyorLeft");
            currentDirection = ConveyorDirection.Left;
        }

        SetAnimationFrame(animationReference.GetCurrentFrame());
    }

    public override void RotateBuilding()
    {
        transform.Rotate(Vector3.up, 90f);
        BendConveyor();
        InitializeItemPositions();
        UpdateItemPositions();
    }

    public override void DestroyBuilding()
    {
        for (int i = 0; i < itemsOnConveyor.Length; i++)
        {
            if (itemsOnConveyor[i] != null)
            {
                Destroy(itemsOnConveyor[i]);
            }
        }

        itemsOnConveyor = new GameObject[itemPositions.Count];
        Destroy(gameObject);
    }
}

public enum ConveyorDirection
{
    Forward,
    Right,
    Left
}