using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Events;

public class Resource : MonoBehaviour
{
    [SerializeField] private string nam;

    private IObjectPool<Resource> resourcePool;
    private bool released = true;
    private float currentTime = 0;

    public void SetPool(IObjectPool<Resource> pool)
    {
        resourcePool = pool;
    }
    
    public void Init()
    {
        released = false;
        currentTime = 0f;
        float randomX = UnityEngine.Random.Range(-2f, 2f);
        float randomZ = UnityEngine.Random.Range(-2f, 2f);
        transform.position = new Vector3(randomX, .5f, randomZ);
    }
    
    public void Add()
    {
        if (released) return;
        bool added = ResourceManager.Instance.AddResource(nam);

        if (added)
        {
            ReleaseResource();
        }
    }

    public void Use()
    {
        if (released) return;
        
        bool used = ResourceManager.Instance.UseResource(nam);
        if (used)
        {
            ResourceManager.Instance.currentResourceCount--;
        }
    }

    private void ReleaseResource()
    {
        released = true;
        if (resourcePool != null)
        {
            resourcePool.Release(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // private void Update()
    // {
    //     if (released) return;
    //
    //     currentTime += Time.deltaTime;
    //     if (currentTime > 0.5f)
    //     {
    //         //Add();
    //     }
    // }
}
