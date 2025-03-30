using UnityEngine;

public class MiningSpot : MonoBehaviour
{
    public GameObject[] itemPrefabs;
    public GameObject GetRandomResource()
    {
        if (itemPrefabs.Length == 0)
        {
            return null;
        }

        return itemPrefabs[Random.Range(0, itemPrefabs.Length)];
    }
}