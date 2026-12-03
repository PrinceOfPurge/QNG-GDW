using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject grenadePrefab;
    [SerializeField] private GameObject medpackPrefab;

    private int MAXRESOURCE = 999999999;
    private float MAXTIMER = 0.5f;
    
    private float timer = 0;

    private void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            SpawnRandomResource();
        }
    }

    private void Update()
    {
        if (ResourceManager.Instance.currentResourceCount >= MAXRESOURCE) return;
        
        timer += Time.deltaTime;
        if (timer >= MAXTIMER)
        {
            timer = 0;
            for (int i = 0; i < 500; i++)
            {
                SpawnRandomResource();
            }
        }
    }
    
    private void SpawnRandomResource()
    {
        string[] types = { "Bullet", "Grenade", "MedPack" };
        int randomIndex = UnityEngine.Random.Range(0, types.Length);
        string chosenType = types[randomIndex];

        GameObject spawnedResource = Instantiate(GetResourcePrefab(chosenType), Vector3.zero, Quaternion.identity);
        var resourceComponent = spawnedResource.GetComponent<Resource>();
        resourceComponent.Init();
        ResourceManager.Instance.currentResourceCount++;
    }
    
    private GameObject GetResourcePrefab(string resourceType)
    {
        GameObject resourceToSpawn;

        switch (resourceType)
        {
            case "Bullet":
                resourceToSpawn = bulletPrefab;
                break;
            case "Grenade":
                resourceToSpawn = grenadePrefab;
                break;
            case "MedPack":
                resourceToSpawn = medpackPrefab;
                break;
            default:
                resourceToSpawn = bulletPrefab;
                break;
        }

        return resourceToSpawn;
    }
}
