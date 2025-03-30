using UnityEngine;

public class GameModes : MonoBehaviour
{
    public GameObject gridRenderer;
    public GameObject buttonsContainer;
    
    public GameObject modeSwitcherBackground;
    public GameObject ViewModeButton;
    public GameObject EditModeButton;
    public GameObject confirmBuildButton;
    public GameObject cancelBuildButton;
    public GameObject buildingSelectPanel;
    
    private bool isEditMode;

    void Start()
    {
        SetGridVisibility();
    }

    public void ToggleMode()
    {
        isEditMode = !isEditMode;
        SetGridVisibility();
    }

    public void SetEditMode()
    {
        isEditMode = true;
        SetGridVisibility();
        ShowBuildingSelectPanel();

        if (modeSwitcherBackground == null) return;
        modeSwitcherBackground.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -92-270, 0);
    }

    public void SetViewMode()
    {
        isEditMode = false;
        SetGridVisibility();
        HideBuildingSelectPanel();
        
        if (modeSwitcherBackground == null) return;
        modeSwitcherBackground.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, -92-40, 0);
    }

    public void ShowConfirmCancelButtons()
    {
        modeSwitcherBackground.SetActive(false);
        ViewModeButton.SetActive(false);
        EditModeButton.SetActive(false);
        confirmBuildButton.SetActive(true);
        cancelBuildButton.SetActive(true);
    }
    
    public void HideConfirmCancelButtons()
    {
        modeSwitcherBackground.SetActive(true);
        ViewModeButton.SetActive(true);
        EditModeButton.SetActive(true);
        confirmBuildButton.SetActive(false);
        cancelBuildButton.SetActive(false);
    }

    void SetGridVisibility()
    {
        if (gridRenderer != null)
        {
            gridRenderer.SetActive(isEditMode);
        }

        if (buttonsContainer != null)
        {
            buttonsContainer.SetActive(isEditMode);
        }
    }

    public void ShowBuildingSelectPanel()
    {
        if (buildingSelectPanel == null) return;
        buildingSelectPanel.SetActive(true);
    }
    
    public void HideBuildingSelectPanel()
    {
        if (buildingSelectPanel == null) return;
        buildingSelectPanel.SetActive(false);
    }

    public bool GetCurrentMode()
    {
        return isEditMode;
    }
}