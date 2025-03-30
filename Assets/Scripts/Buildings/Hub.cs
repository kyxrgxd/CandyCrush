using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hub : Building, IItemHandler
{
    public Text happinessCounter;
    private BuildSystem buildSystem;
    private Dictionary<string, int> itemValues;
    private Dictionary<string, float> itemCurrentValues;
    private Dictionary<string, float> itemSupplyRates;
    private Dictionary<string, float> previousSupplyRates;

    public int happinessValue;
    public List<GameObject> inputConveyors;

    private float updatesDelay = 0.1f;
    private float decreaseInterval = 60f;
    private float decreasePercentage = 0.1f;
    private float minValueMultiplier = 0.1f;

    void Start()
    {
        base.Start();
        SetBuildSystem();
        inputConveyors = new List<GameObject>();

        LoadAnimationFrames("Animations/Hub");
        StartAnimation();

        happinessValue = 0;
        happinessCounter = GameObject.Find("HappinessCounter").GetComponent<Text>();

        SetItemValues();
        InitializeCurrentValues();
        StartCoroutine(ProcessItems());
        StartCoroutine(CheckAndDecreaseValues());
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

    private void SetItemValues()
    {
        itemValues = new Dictionary<string, int>
        {
            { "Shapeless Pastry", 10 }
        };
    }

    private void InitializeCurrentValues()
    {
        itemCurrentValues = new Dictionary<string, float>();
        itemSupplyRates = new Dictionary<string, float>();
        previousSupplyRates = new Dictionary<string, float>();

        foreach (var item in itemValues)
        {
            itemCurrentValues[item.Key] = item.Value;
            itemSupplyRates[item.Key] = 0f;
            previousSupplyRates[item.Key] = -1f;
        }
    }

    void Update()
    {
        base.Update();
    }

    public bool AcceptItem(GameObject item)
    {
        if (item == null || !item.GetComponent<Item>()) return false;

        string itemName = item.GetComponent<Item>().itemName.Trim();

        if (!itemValues.ContainsKey(itemName)) return false;

        StartCoroutine(MoveItemSmoothly(item, transform.position + Vector3.down));
        return true;
    }

    private IEnumerator ProcessItems()
    {
        while (true)
        {
            yield return new WaitForSeconds(updatesDelay);
            SetInputConveyors();

            Dictionary<string, int> itemCount = new Dictionary<string, int>();

            foreach (GameObject inputConveyor in inputConveyors)
            {
                GameObject item = inputConveyor.GetComponent<IItemHandler>().GetItem();

                if (item == null) continue;
                if (item.GetComponent<Item>() == null) continue;

                string itemName = item.GetComponent<Item>().itemName.Trim();

                if (!itemCount.ContainsKey(itemName))
                {
                    itemCount[itemName] = 0;
                }
                itemCount[itemName]++;

                if (itemValues.ContainsKey(itemName))
                {
                    StartCoroutine(MoveItemSmoothly(item, transform.position + Vector3.down));
                }
            }

            UpdateSupplyRates(itemCount);
            UpdateHappinessCounter();
        }
    }

    private void SetInputConveyors()
    {
        GameObject forwardObject = buildSystem.GetObjectForward(gameObject, 3);
        GameObject backwardObject = buildSystem.GetObjectBackward(gameObject, 3);
        GameObject leftObject = buildSystem.GetObjectLeft(gameObject, 3);
        GameObject rightObject = buildSystem.GetObjectRight(gameObject, 3);

        inputConveyors.Clear();

        if (forwardObject != null)
        {
            Conveyor foundInputConveyor = forwardObject.GetComponentInChildren<Conveyor>();
            if (foundInputConveyor != null && Mathf.Approximately(forwardObject.transform.rotation.eulerAngles.y, 180f))
            {
                inputConveyors.Add(foundInputConveyor.gameObject);
            }
        }

        if (backwardObject != null)
        {
            Conveyor foundInputConveyor = backwardObject.GetComponentInChildren<Conveyor>();
            if (foundInputConveyor != null && Mathf.Approximately(backwardObject.transform.rotation.eulerAngles.y, 0f))
            {
                inputConveyors.Add(foundInputConveyor.gameObject);
            }
        }

        if (leftObject != null)
        {
            Conveyor foundInputConveyor = leftObject.GetComponentInChildren<Conveyor>();
            if (foundInputConveyor != null && Mathf.Approximately(leftObject.transform.rotation.eulerAngles.y, 90f))
            {
                inputConveyors.Add(foundInputConveyor.gameObject);
            }
        }

        if (rightObject != null)
        {
            Conveyor foundInputConveyor = rightObject.GetComponentInChildren<Conveyor>();
            if (foundInputConveyor != null && Mathf.Approximately(rightObject.transform.rotation.eulerAngles.y, 270f))
            {
                inputConveyors.Add(foundInputConveyor.gameObject);
            }
        }
    }

    private void UpdateSupplyRates(Dictionary<string, int> itemCount)
    {
        foreach (var item in itemCount)
        {
            if (!itemSupplyRates.ContainsKey(item.Key)) continue;

            float newRate = item.Value / updatesDelay;
            itemSupplyRates[item.Key] += newRate;
        }
    }

    private IEnumerator CheckAndDecreaseValues()
    {
        while (true)
        {
            yield return new WaitForSeconds(decreaseInterval);

            foreach (var item in itemSupplyRates.Keys)
            {
                if (Mathf.Approximately(itemSupplyRates[item], previousSupplyRates[item]))
                {
                    if (itemCurrentValues[item] > itemValues[item] * minValueMultiplier)
                    {
                        itemCurrentValues[item] -= itemCurrentValues[item] * decreasePercentage;

                        if (itemCurrentValues[item] < itemValues[item] * minValueMultiplier)
                        {
                            itemCurrentValues[item] = itemValues[item] * minValueMultiplier;
                        }
                    }
                }
                else
                {
                    itemCurrentValues[item] = itemValues[item];
                }

                previousSupplyRates[item] = itemSupplyRates[item];
                itemSupplyRates[item] = 0;
            }
        }
    }

    private IEnumerator MoveItemSmoothly(GameObject item, Vector3 targetPosition)
    {
        float speed = 5f;
        while (Vector3.Distance(item.transform.position, targetPosition) > 0.1f)
        {
            item.transform.position =
                Vector3.MoveTowards(item.transform.position, targetPosition, speed * Time.deltaTime);
            yield return null;
        }

        SellItem(item);
    }

    private void SellItem(GameObject item)
    {
        if (item == null || !item.GetComponent<Item>()) return;

        string itemName = item.GetComponent<Item>().itemName.Trim();

        if (!itemCurrentValues.ContainsKey(itemName)) return;

        happinessValue += Mathf.FloorToInt(itemCurrentValues[itemName]);
        Destroy(item);
    }

    private void UpdateHappinessCounter()
    {
        happinessCounter.text = happinessValue.ToString();
    }

    public GameObject GetItem()
    {
        return null;
    }

    public override void DestroyBuilding()
    {
    }

    public override void RotateBuilding()
    {
    }
}