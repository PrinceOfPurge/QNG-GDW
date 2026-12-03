using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour, IObserver
{

    [SerializeField] private List<Subject> playerSubject;
    [SerializeField] RectTransform playerHealthBar;
    [SerializeField] private TextMeshProUGUI ammoText;

    private void OnEnable()
    {
        foreach(Subject i in playerSubject){

            i.AddObserver(this);
        }
    }

    private void OnDisable()
    {

        foreach (Subject i in playerSubject)
        {

            i.RemoveObserver(this);
        }
    }



    public void OnNotify(PlayerEvents events, float value, float maxValue)
    {
        if(events == PlayerEvents.tookDamage)
        {

            playerHealthBar.localScale = new Vector3(value/maxValue,1,1);
        }

        if(events == PlayerEvents.shoot)
        {
            ammoText.text = value + " / " + maxValue +" ammo";
        
        
        }
    }

}
