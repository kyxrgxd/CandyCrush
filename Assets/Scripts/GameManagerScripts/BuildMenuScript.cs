using UnityEngine;
using UnityEngine.UI;

public class BuildMenuController : MonoBehaviour
{
    public GameObject conveyorContent;
    public GameObject miningContent;
    public GameObject productionContent;

    public void ShowConveyors()
    {
        HideAllCategories();
        conveyorContent.SetActive(true);
    }

    public void ShowMiningBuildings()
    {
        HideAllCategories();
        miningContent.SetActive(true);
    }

    public void ShowProductionBuildings()
    {
        HideAllCategories();
        productionContent.SetActive(true);
    }

    private void HideAllCategories()
    {
        conveyorContent.SetActive(false);
        miningContent.SetActive(false);
        productionContent.SetActive(false);
    }
}
