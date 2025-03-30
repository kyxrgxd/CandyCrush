using UnityEngine;

public class BushesManager : MonoBehaviour
{
    public GameObject bushPrefab;
    public GameObject bushesParent;
    public float bushSpawnChance = 0.15f;
    
    private int mapWidth;
    private int mapHeight;
    private readonly float additionalWidth = 20.5f;
    private readonly float additionalHeight = 20.5f;
    
    void OnEnable()
    {
        Camera mainCamera = Camera.main;
        bushesParent = null;

        if (mainCamera == null)
        {
            Debug.LogError("Cannot find main camera");
            return;
        }

        mapWidth = (int) mainCamera.GetComponent<MobileCameraController>().panLimitMax.x;
        mapHeight = (int) mainCamera.GetComponent<MobileCameraController>().panLimitMax.y;
        
        GenerateBushes();
    }
    
    void Start()
    {
        Camera mainCamera = Camera.main;
        bushesParent = null;

        if (mainCamera == null)
        {
            Debug.LogError("Cannot find main camera");
            return;
        }

        mapWidth = (int) mainCamera.GetComponent<MobileCameraController>().panLimitMax.x;
        mapHeight = (int) mainCamera.GetComponent<MobileCameraController>().panLimitMax.y;
        
        GenerateBushes();
    }
    
    void GenerateBushes()
    {
        bushesParent = GameObject.Find("Bushes");
        
        if (bushesParent == null)
        {
            bushesParent = new GameObject("Bushes");
        }
        
        else
        {
            foreach (Transform child in bushesParent.transform)
            {
                Destroy(child.gameObject);
            }
        }
        
        for (float x = -additionalWidth; x < mapWidth + additionalWidth; x++)
        {
            for (float y = -additionalHeight; y < mapHeight + additionalHeight; y++)
            {
                if (Random.value <= bushSpawnChance)
                {
                    Vector3 spawnPosition = new Vector3(x, 0.4f, y);
                    GameObject bush = Instantiate(bushPrefab,
                        spawnPosition, 
                        Quaternion.Euler(90, 0, 0),
                        bushesParent.transform);
                    bush.layer = LayerMask.NameToLayer("Bushes");
                }
            }
        }
    }
}