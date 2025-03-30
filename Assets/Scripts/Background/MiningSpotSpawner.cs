using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class MiningSpotSpawner : MonoBehaviour
{
    public GameObject[] miningSpotPrefabs;
    private readonly int miningSpotGroupCount = 9;
    private readonly int minSpotsPerGroup = 8;
    private readonly int maxSpotsPerGroup = 18;

    private readonly float minRadiusX = 8f;
    private readonly float maxRadiusX = 30f;
    private readonly float minRadiusZ = 8f;
    private readonly float maxRadiusZ = 70f;
    
    private readonly float minDistanceBetweenGroups = 50f;
    private readonly float cellSize = 1f;
    private readonly float maxSpotDistanceFromGroupCenter = 3f;
    public LayerMask bushLayerMask;
    private readonly float bushCheckRadius = 1f;
    private GameObject miningSpotsParent;
    private readonly Vector3 spawnCenter = new Vector3(40.5f, 0, 90.5f);

    private readonly float gridHeightOffset = 0.4f;
    private List<Vector3> existingGroups = new List<Vector3>();
    private int currentPrefabIndex = 0;

    void Awake()
    {
        miningSpotsParent = new GameObject("MiningSpots");
        miningSpotsParent.transform.position = spawnCenter;
        SpawnMiningGroups();
    }

    private void SpawnMiningGroups()
    {
        for (int g = 0; g < miningSpotGroupCount; g++)
        {
            Vector3 groupCenter = GetValidGroupCenter();
            existingGroups.Add(groupCenter);

            int spotsInGroup = Random.Range(minSpotsPerGroup, maxSpotsPerGroup + 1);
            GameObject selectedPrefab = GetNextPrefab();

            SpawnMiningSpots(groupCenter, spotsInGroup, selectedPrefab);
        }
    }

    private GameObject GetNextPrefab()
    {
        GameObject prefab = miningSpotPrefabs[currentPrefabIndex];
        currentPrefabIndex = (currentPrefabIndex + 1) % miningSpotPrefabs.Length;
        return prefab;
    }

    private Vector3 GetValidGroupCenter()
    {
        const int maxAttempts = 500;
        int attempts = 0;
        Vector3 candidateCenter = Vector3.zero;
        bool valid = false;

        while (attempts < maxAttempts && !valid)
        {
            Vector2 randomOffset = Random.insideUnitCircle * Math.Max(maxRadiusX, maxRadiusZ);
            
            // if inside min radius, skip
            if (randomOffset.magnitude < new Vector2(minRadiusX, minRadiusZ).magnitude) continue;


            float tempX = randomOffset.x;
            if (tempX > 0)
            {
                if (tempX > maxRadiusX - maxSpotDistanceFromGroupCenter) continue;
            }
            else
            {
                if (tempX < -maxRadiusX + maxSpotDistanceFromGroupCenter) continue;
            }

            float tempY = randomOffset.y;
            if (tempY > 0)
            {
                if (tempY > maxRadiusZ - maxSpotDistanceFromGroupCenter) continue;
            }
            else
            {
                if (tempY < -maxRadiusZ + maxSpotDistanceFromGroupCenter) continue;
            }

            Vector3 rawGroupCenter = new Vector3(
                spawnCenter.x + randomOffset.x,
                gridHeightOffset,
                spawnCenter.z + randomOffset.y
            );

            candidateCenter = SnapToGrid(rawGroupCenter);

            valid = true;
            foreach (Vector3 existingCenter in existingGroups)
            {
                float distance = Vector3.Distance(candidateCenter, existingCenter);
                if (distance < minDistanceBetweenGroups)
                {
                    valid = false;
                    break;
                }
            }

            attempts++;
        }

        if (!valid)
        {
            Debug.LogWarning("Cannot find valid group center after " + maxAttempts + " attempts.");
        }

        return candidateCenter;
    }

    private void SpawnMiningSpots(Vector3 groupCenter, int spotsInGroup, GameObject selectedPrefab)
    {
        HashSet<Vector3> usedPositions = new HashSet<Vector3>();
        int attempts = 0;
        int placedSpots = 0;

        while (placedSpots < spotsInGroup && attempts < spotsInGroup * 10)
        {
            Vector2 randomOffset = Random.insideUnitCircle * maxSpotDistanceFromGroupCenter;
            Vector3 spawnPos = new Vector3(groupCenter.x + randomOffset.x, gridHeightOffset, groupCenter.z + randomOffset.y);
            spawnPos = SnapToGrid(spawnPos);

            if (usedPositions.Contains(spawnPos))
            {
                attempts++;
                continue;
            }
            
            GameObject bush = FindBushAtPosition(spawnPos, bushCheckRadius, bushLayerMask);
            if (bush != null)
            {
                Destroy(bush);
            }

            Instantiate(selectedPrefab, spawnPos, Quaternion.identity, miningSpotsParent.transform);
            usedPositions.Add(spawnPos);
            placedSpots++;
        }
    }
    
    private GameObject FindBushAtPosition(Vector3 position, float radius, LayerMask layerMask)
    {
        Collider[] colliders = Physics.OverlapSphere(position, radius, layerMask);
        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag("Bush"))
            {
                Debug.Log("Bush found at " + position);
                return collider.gameObject;
            }
        }
        return null;
    }

    private Vector3 SnapToGrid(Vector3 position)
    {
        float snappedX = Mathf.Round(position.x / cellSize) * cellSize + 0.5f;
        float snappedZ = Mathf.Round(position.z / cellSize) * cellSize + 0.5f;
        return new Vector3(snappedX, gridHeightOffset, snappedZ);
    }
}