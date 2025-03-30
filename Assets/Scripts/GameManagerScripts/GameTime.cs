using System.Collections;
using UnityEngine;

public class GameTime : MonoBehaviour
{
    public static GameTime Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Debug.Log("GameTime instance created");
            Instance = this;
        }
        else
        {
            Debug.LogError("Duplicate GameTime instance detected. Destroying...");
           // Destroy(gameObject);
        }
    }

    public void StartTickCoroutine(MonoBehaviour obj, IEnumerator coroutine)
    {
        Debug.Log("Coroutine started");
        obj.StartCoroutine(coroutine);
    }
}