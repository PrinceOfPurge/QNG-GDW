using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ResourcePool = UnityEngine.Pool.ObjectPool<Resource>;

public class ResourceSpawner : MonoBehaviour
{
    [SerializeField] private Resource bulletPrefab;
    [SerializeField] private Resource grenadePrefab;
    [SerializeField] private Resource medpackPrefab;

    private int defaultpoolCapacity = 500;
    private int maxPoolSize = 2000;

    private int MAXRESOURCE = 999999999;
    private float MAXTIMER = 2f;
    
    private float timer = 0;

    private ResourcePool bulletPool;
    private ResourcePool grenadePool;
    private ResourcePool medpackPool;

    private Dictionary<string, ResourcePool> pools;
    private string[] types = { "Bullet", "Grenade", "MedPack" };

    private void Awake()
    {
        bulletPool = new ResourcePool(
            createFunc: () => CreateResource(bulletPrefab, bulletPool),
            actionOnGet: null,
            actionOnRelease: r => r.gameObject.SetActive(false),
            actionOnDestroy: r => Destroy(r.gameObject),
            collectionCheck: false,
            defaultCapacity: defaultpoolCapacity,
            maxSize: maxPoolSize
        );

        grenadePool = new ResourcePool(
            createFunc: () => CreateResource(grenadePrefab, grenadePool),
            actionOnGet: null,
            actionOnRelease: r => r.gameObject.SetActive(false),
            actionOnDestroy: r => Destroy(r.gameObject),
            collectionCheck: false,
            defaultCapacity: defaultpoolCapacity,
            maxSize: maxPoolSize
        );

        medpackPool = new ResourcePool(
            createFunc: () => CreateResource(medpackPrefab, medpackPool),
            actionOnGet: null,
            actionOnRelease: r => r.gameObject.SetActive(false),
            actionOnDestroy: r => Destroy(r.gameObject),
            collectionCheck: false,
            defaultCapacity: defaultpoolCapacity,
            maxSize: maxPoolSize
        );

        pools = new Dictionary<string, ResourcePool>
        {
            { "Bullet", bulletPool },
            { "Grenade", grenadePool },
            { "MedPack", medpackPool }
        };
    }
    
    private Resource CreateResource(Resource prefab, ResourcePool pool)
    {
        Resource newResource = Instantiate(prefab);
        newResource.gameObject.SetActive(false);
        newResource.SetPool(pool);
        return newResource;
    }

    private void Start()
    {
        for (int i = 0; i < 5; i++)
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
            for (int i = 0; i < 5; i++)
            {
                SpawnRandomResource();
            }
        }
    }
    
    private void SpawnRandomResource()
    {
        int randomIndex = UnityEngine.Random.Range(0, types.Length);
        string chosenType = types[randomIndex];

        Resource spawnedResource = pools[chosenType].Get();
        spawnedResource.gameObject.SetActive(true);
        spawnedResource.Init();
        ResourceManager.Instance.currentResourceCount++;
    }
}
