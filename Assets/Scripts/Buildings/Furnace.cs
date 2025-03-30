using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Furnace : Building, IItemHandler
{
    public List<GameObject> resultPrefabs;
    private List<FurnaceRecipe> recipes;
    private FurnaceRecipe currentRecipe;
    
    private List<GameObject> componentItems;
    private GameObject resultItem;
    
    private float movementSpeed = 5f;
    private bool isProcessing = false;
    
    public AudioClip furnaceSound; 
    private AudioSource audioSource;
    private Camera mainCamera; 
    public float maxDistance = 10f; 
    public float minVolume = 0.1f;
    public float maxVolume = 1.0f;

    void Start()
    {
        base.Start();
        LoadAnimationFrames("Animations/Furnace");

        componentItems = new List<GameObject>();
        
        InitializeRecipes();
        SelectRecipe("Shapeless Pastry");

        audioSource = gameObject.AddComponent<AudioSource>();
        if (furnaceSound != null)
        {
            audioSource.clip = furnaceSound;
            audioSource.loop = true;
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0.0f; 
            audioSource.volume = maxVolume; 
            Debug.Log("AudioSource для печи успешно инициализирован.");
        }
        else
        {
            Debug.LogError("furnaceSound не назначен!");
        }
        
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("Main Camera not found!");
        }

        StartCoroutine(ProcessItems());
    }

    void Update()
    {
        base.Update();
        
        if (audioSource.isPlaying && mainCamera != null)
        {
            float distance = Vector3.Distance(transform.position, mainCamera.transform.position);
            
            float volume = Mathf.Lerp(maxVolume, minVolume, distance / maxDistance);
            volume = Mathf.Clamp(volume, minVolume, maxVolume); 

            audioSource.volume = volume;
            Debug.Log($"Громкость печи: {audioSource.volume}");
        }
    }

    void InitializeRecipes()
    {
        recipes = new List<FurnaceRecipe>{
            new FurnaceRecipe
            {
                recipeName = "Shapeless Pastry",
                components = new List<RecipeItem>
                {
                    new RecipeItem { itemName = "Sand Pastry", quantity = 4 }
                },
                processingTime = 1f,
                result = new RecipeItem { itemName = "Shapeless Pastry", quantity = 1 },
                resultPrefab = resultPrefabs[0]
            }
        };
    }
    
    void SelectRecipe(string recipeName)
    {
        if (recipes == null || recipes.Count == 0 || string.IsNullOrEmpty(recipeName))
        {
            Debug.LogError("Incorrect recipe list or recipe name!");
            return;
        }
        
        currentRecipe = recipes.Find(recipe => recipe.recipeName == recipeName);
    }

    public bool AcceptItem(GameObject item)
    {
        // Get component item
        if (item == null || !item.GetComponent<Item>()) return false;
        
        string itemName = item.GetComponent<Item>().itemName.Trim();
        
        if (currentRecipe == null
            || currentRecipe.components == null
            || currentRecipe.components.Count == 0
            || string.IsNullOrEmpty(itemName))
        {
            return false;
        }
        
        RecipeItem component = currentRecipe.components.Find(c => c.itemName == itemName);
        if (component == null)
        {
            Debug.Log("Component not found in recipe!");
            return false;
        }
        
        componentItems.Add(item);
        StartCoroutine(MoveItemSmoothly(item, transform.position + Vector3.down));
        return true;
    }

    public GameObject GetItem()
    {
        // get result item
        if (resultItem == null) return null;

        GameObject itemToReturn = resultItem;
        resultItem = null;
        return itemToReturn;
    }
    
    private IEnumerator ProcessItems()
    {
        while (true)
        {
            if (isProcessing || currentRecipe == null)
            {
                yield return null;
                continue;
            }
            
            if (componentItems.Count < currentRecipe.components.Count)
            {
                yield return null;
                continue;
            }

            bool hasAllComponents = true;
            foreach (RecipeItem component in currentRecipe.components)
            {
                if (componentItems.FindAll(i => i.GetComponent<Item>().itemName == component.itemName)
                        .Count < component.quantity)
                {
                    hasAllComponents = false;
                    break;
                }
            }
            
            if (!hasAllComponents || resultItem != null)
            {
                yield return null;
                continue;
            }
            
            foreach (RecipeItem component in currentRecipe.components)
            {
                for (int i = 0; i < component.quantity; i++)
                {
                    GameObject item = componentItems.Find(i => i.GetComponent<Item>().itemName == component.itemName);
                    componentItems.Remove(item);
                    Destroy(item);
                }
            }
            
            isProcessing = true;
            StartAnimation();
            
            yield return new WaitForSeconds(currentRecipe.processingTime);

            GameObject result = Instantiate(currentRecipe.resultPrefab, transform.position + Vector3.down, Quaternion.identity);
            result.GetComponent<Item>().itemName = currentRecipe.result.itemName;
            resultItem = result;

            isProcessing = false;
            StopAnimation();
        }
    }
    
    private IEnumerator MoveItemSmoothly(GameObject item, Vector3 targetPosition)
    {
        if (item == null) yield break;
        if (item.gameObject == null) yield break;

        Vector3 startPosition = item.transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < currentRecipe.processingTime)
        {
            item.transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / currentRecipe.processingTime);
            elapsedTime += Time.deltaTime * movementSpeed;
            yield return null;
        }

        item.transform.position = targetPosition;
    }

    public override void DestroyBuilding()
    {
        componentItems.ForEach(Destroy);
        if (resultItem != null) Destroy(resultItem);
        Destroy(gameObject);
    }

    public override void RotateBuilding()
    {
    }
}

public class FurnaceRecipe
{
    public string recipeName;
    public List<RecipeItem> components;
    public float processingTime;
    public RecipeItem result;
    public GameObject resultPrefab;
}

public class RecipeItem
{
    public string itemName;
    public int quantity;
}
