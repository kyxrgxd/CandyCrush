using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public GameObject conveyorPrefab;
    public GameObject drillPrefab;
    public GameObject furnacePrefab;
    

   /* public void Save()
    {
        GameData gameData = new GameData();
        gameData.buildings = new List<BuildingData>();

        // Сканируем все здания
        foreach (Building building in FindObjectsOfType<Building>())
        {
            BuildingData buildingData = new BuildingData
            {
                type = building.buildingType,
                position = building.transform.position
            };

            gameData.buildings.Add(buildingData);
        }

        saveSystem.SaveGame(gameData);
    }
*/

   void ApplyLoadedData()
   {
       // Удаляем существующие здания
       foreach (Building building in FindObjectsOfType<Building>())
       {
           Destroy(building.gameObject);
       }

       // Восстанавливаем здания
   }
}