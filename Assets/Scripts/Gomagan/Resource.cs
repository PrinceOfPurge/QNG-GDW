using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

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
            print(nam + "Added");
            ResourceManager.Instance.currentResourceCount--;
            ReleaseResource();
        }
        else
        {
            print("Max" + nam + " Reached");
        }
    }

    public void Use()
    {
        bool used = ResourceManager.Instance.UseResource(nam);
        if (used)
        {
            print(nam + "Used");
        }
        else
        {
            print("No " + nam +" Left");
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

    private void Update()
    {
        if (released) return;

        currentTime += Time.deltaTime;
        if (currentTime > 0.5f)
        {
            Add();
        }
    }
}
