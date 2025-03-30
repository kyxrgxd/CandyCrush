using System.Collections;
using UnityEngine;

public class Manipulator : Building
{
    private BuildSystem buildSystem;
    private IItemHandler inputItemHandler;
    private IItemHandler outputItemHandler;

    private GameObject currentItem;
    public float grabDelay = 1f;
    private float movementSpeed = 5f;

    private void Start()
    {
        StartCoroutine(MoveItems());

        SetBuildSystem();

        SetInputOutput();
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

    private void SetInputOutput()
    {
        if (buildSystem == null) return;

        GameObject possibleInputObject = buildSystem.GetObjectBackward(gameObject);
        if (possibleInputObject == null) return;
        GameObject possibleOutputObject = buildSystem.GetObjectForward(gameObject);
        if (possibleOutputObject == null) return;

        IItemHandler inputHandler = possibleInputObject.GetComponent<IItemHandler>();
        if (inputHandler != null)
        {
            inputItemHandler = inputHandler;
            Debug.Log("inputpos: " + possibleInputObject.transform.position);
        }

        IItemHandler outputHandler = possibleOutputObject.GetComponent<IItemHandler>();
        Manipulator manipulator = possibleOutputObject.GetComponent<Manipulator>();
        if (outputHandler != null && manipulator == null)
        {
            outputItemHandler = outputHandler;
            Debug.Log("outpos: " + possibleOutputObject.transform.position);
        }
    }

    private IEnumerator MoveItems()
    {
        while (true)
        {
            yield return new WaitForSeconds(grabDelay);
            SetInputOutput();

            if (inputItemHandler == null || outputItemHandler == null) continue;

            while (currentItem == null)
            {
                currentItem = inputItemHandler.GetItem();
                if (currentItem == null)
                {
                    yield return null;
                }
            }

            yield return StartCoroutine(MoveItemSmoothly(currentItem, transform.position));

            GameObject itemToTransfer = currentItem;
            bool transferResult = outputItemHandler.AcceptItem(itemToTransfer);
            
            if (transferResult)
            {
                currentItem = null;
            }
        }
    }

    private IEnumerator MoveItemSmoothly(GameObject item, Vector3 targetPosition)
    {
        if (item == null) yield break;
        if (item.gameObject == null) yield break;

        Vector3 startPosition = item.transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < grabDelay)
        {
            item.transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / grabDelay);
            elapsedTime += Time.deltaTime * movementSpeed;
            yield return null;
        }

        item.transform.position = targetPosition;
    }

    public override void DestroyBuilding()
    {
        if (currentItem != null) Destroy(currentItem);
        Destroy(gameObject);
    }

    public override void RotateBuilding()
    {
        transform.Rotate(Vector3.up, 90);
        if (currentItem != null) Destroy(currentItem);
        currentItem = null;
        inputItemHandler = null;
        outputItemHandler = null;
        SetInputOutput();
    }
}