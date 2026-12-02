using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUI : MonoBehaviour, IObserver
{

    [SerializeField] Subject playerSubject;
    [SerializeField] RectTransform playerHealthBar;



    private void OnEnable()
    {
        playerSubject.AddObserver(this);
    }

    private void OnDisable()
    {
        playerSubject.RemoveObserver(this);
    }



    public void OnNotify(PlayerEvents events, float value, float maxValue)
    {
        if(events == PlayerEvents.tookDamage)
        {
            playerHealthBar.localScale = new Vector3(value/maxValue,0,0);
        }
    }

}
