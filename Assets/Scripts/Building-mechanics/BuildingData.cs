using UnityEngine;

[CreateAssetMenu(fileName = "BuildingData", menuName = "Buildings/BuildingData")]
public partial class BuildingData : ScriptableObject
{
    public string buildingName;
    public Category category;
    public GameObject buildingPrefab;
    public GameObject ghostPrefab;
    public Vector2Int size;
    public bool isRotatable;
}

public enum Category {
    Logistics,
    Mining,
    Production
}