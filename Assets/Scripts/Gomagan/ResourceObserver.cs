using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ResourceObserver : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI collected;

    private int currentCollected = 0;
    
    private void Awake()
    {
        print("AWOKEN");
    }

    private void Start()
    {
        collected.text = currentCollected.ToString() + "/10";
    }

    private void OnEnable()
    {
        ResourceManager.OnResourceCollected += AddToResource;
    }

    private void OnDisable()
    {
        ResourceManager.OnResourceCollected -= AddToResource;
    }
    
    private void AddToResource()
    {
        if (currentCollected >= 10) return;
        currentCollected++;
        collected.text = currentCollected.ToString() + "/10";
    }
}
