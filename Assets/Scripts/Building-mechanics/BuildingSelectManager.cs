using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class BuildingSelectManager : MonoBehaviour
{
    public GameObject buildSystem;

    public GameObject categoryLogisticsButton;
    public GameObject categoryMiningButton;
    public GameObject categoryProductionButton;
    public GameObject buildingSelectCategoryBackground;

    public GameObject buildingSelectInternal;
    public GameObject buildingSelectButton;

    private List<GameObject> buildingSelectButtons = new();

    void Start()
    {
        SelectLogisticsCategory();
    }

    void Update()
    {
    }

    public void SelectLogisticsCategory()
    {
        if (buildingSelectCategoryBackground == null) return;
        buildingSelectCategoryBackground.GetComponent<RectTransform>()
            .anchoredPosition = new Vector3(128, -94, 0);
        ShowLogisticsBuildings();
    }

    public void SelectMiningCategory()
    {
        if (buildingSelectCategoryBackground == null) return;
        buildingSelectCategoryBackground.GetComponent<RectTransform>()
            .anchoredPosition = new Vector3(316, -94, 0);
        ShowMiningBuildings();
    }

    public void SelectProductionCategory()
    {
        if (buildingSelectCategoryBackground == null) return;
        buildingSelectCategoryBackground.GetComponent<RectTransform>()
            .anchoredPosition = new Vector3(504, -94, 0);
        ShowProductionBuildings();
    }

    void HideBuildingSelectButtons()
    {
        foreach (var selectButton in buildingSelectButtons)
        {
            Destroy(selectButton);
        }
        
        buildingSelectButtons.Clear();
    }

    void ShowLogisticsBuildings()
    {
        HideBuildingSelectButtons();

        int yOffset = -90;
        
        foreach (var buildingData in buildSystem.GetComponent<BuildSystem>().buildingsData)
        {
            if (buildingData.category == Category.Logistics)
            {
                GameObject buttonInstance =
                    Instantiate(buildingSelectButton, buildingSelectInternal.transform);
                buttonInstance.GetComponent<Button>()
                    .GetComponentInChildren<Text>().text = buildingData.buildingName;
                
                buttonInstance.transform.SetParent(buildingSelectInternal.transform);
                buttonInstance.GetComponent<RectTransform>()
                    .anchoredPosition = new Vector2(0, yOffset);

                buttonInstance.GetComponent<Button>().onClick.AddListener(() => {
                    buildSystem.GetComponent<BuildSystem>().SelectBuildingData(buildingData); 
                });
                
                buildingSelectButtons.Add(buttonInstance);
                yOffset -= 150;
            }
        }
    }

    void ShowMiningBuildings()
    {
        HideBuildingSelectButtons();

        int yOffset = -90;
        
        foreach (var buildingData in buildSystem.GetComponent<BuildSystem>().buildingsData)
        {
            if (buildingData.category == Category.Mining)
            {
                GameObject buttonInstance =
                    Instantiate(buildingSelectButton, buildingSelectInternal.transform);
                buttonInstance.GetComponent<Button>()
                    .GetComponentInChildren<Text>().text = buildingData.buildingName;
                
                buttonInstance.transform.SetParent(buildingSelectInternal.transform);
                buttonInstance.GetComponent<RectTransform>()
                    .anchoredPosition = new Vector2(0, yOffset);

                buttonInstance.GetComponent<Button>().onClick.AddListener(() => {
                    buildSystem.GetComponent<BuildSystem>().SelectBuildingData(buildingData);
                });

                buildingSelectButtons.Add(buttonInstance);
                yOffset -= 150;
            }
        }
    }
    
    void ShowProductionBuildings()
    {
        HideBuildingSelectButtons();

        int yOffset = -90;
        
        foreach (var buildingData in buildSystem.GetComponent<BuildSystem>().buildingsData)
        {
            if (buildingData.category == Category.Production)
            {
                GameObject buttonInstance =
                    Instantiate(buildingSelectButton, buildingSelectInternal.transform);
                buttonInstance.GetComponent<Button>()
                    .GetComponentInChildren<Text>().text = buildingData.buildingName;
                
                buttonInstance.transform.SetParent(buildingSelectInternal.transform);
                buttonInstance.GetComponent<RectTransform>()
                    .anchoredPosition = new Vector2(0, yOffset);

                buttonInstance.GetComponent<Button>().onClick.AddListener(() => {
                    buildSystem.GetComponent<BuildSystem>().SelectBuildingData(buildingData);
                });

                buildingSelectButtons.Add(buttonInstance);
                yOffset -= 150;
            }
        }
    }
}