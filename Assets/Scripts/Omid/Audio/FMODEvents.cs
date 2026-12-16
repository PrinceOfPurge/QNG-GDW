using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity; 

public class FMODEvents : MonoBehaviour
{
    [field: Header("Ambience")]
    [field: SerializeField] public EventReference ambience { get; private set; }
    
    [field: Header("Music")]
    [field: SerializeField] public EventReference music { get; private set; }
    
    [field: Header("Player SFX")]
    [field: SerializeField] public EventReference SeatSwitch { get; private set; }
    [field: SerializeField] public EventReference Shoot { get; private set; }
    [field: SerializeField] public EventReference dryFire { get; private set; }
    [field: SerializeField] public EventReference Reload { get; private set; }
    
    [field: Header("Zombie SFX")]
    [field: SerializeField] public EventReference ScornGrowl { get; private set; }
    [field: SerializeField] public EventReference Headshot { get; private set; }
    [field: SerializeField] public EventReference Bodyshot { get; private set; }
    [field: SerializeField] public EventReference TruckHit { get; private set; }
    
    [field: Header("World SFX")]
    [field: SerializeField] public EventReference DoorOpen { get; private set; }
    [field: SerializeField] public EventReference DoorClose { get; private set; }
    
    [Header("Narrative Dialogue")]
    public FMODUnity.EventReference[] narrativeLines;

    public static FMODEvents instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            // Transfer any scene-specific FMOD events assigned in the newly loaded scene
            instance.MergeFrom(this);
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void MergeFrom(FMODEvents incoming)
    {
        if (!incoming.ambience.IsNull) ambience = incoming.ambience;
        if (!incoming.music.IsNull) music = incoming.music;

        if (!incoming.SeatSwitch.IsNull) SeatSwitch = incoming.SeatSwitch;
        if (!incoming.Shoot.IsNull) Shoot = incoming.Shoot;
        if (!incoming.dryFire.IsNull) dryFire = incoming.dryFire;
        if (!incoming.Reload.IsNull) Reload = incoming.Reload;

        if (!incoming.ScornGrowl.IsNull) ScornGrowl = incoming.ScornGrowl;
        if (!incoming.Headshot.IsNull) Headshot = incoming.Headshot;
        if (!incoming.Bodyshot.IsNull) Bodyshot = incoming.Bodyshot;
        if (!incoming.TruckHit.IsNull) TruckHit = incoming.TruckHit;

        if (!incoming.DoorOpen.IsNull) DoorOpen = incoming.DoorOpen;
        if (!incoming.DoorClose.IsNull) DoorClose = incoming.DoorClose;

        if (incoming.narrativeLines != null && incoming.narrativeLines.Length > 0)
            narrativeLines = incoming.narrativeLines;
    }
}