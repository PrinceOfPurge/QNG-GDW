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
    private bool achievementRecieved = false;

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
        if (achievementRecieved) return;
        if (currentCollected <= 9)
        {
            currentCollected++;
            collected.text = currentCollected.ToString() + "/10";

            if (currentCollected >= 10)
            {
                print("Achievement Unlocked: Collect 10 resources!");
                achievementRecieved = true;
            }
        }
        
    }
}
