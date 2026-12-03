using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LargeZombieSpawner : MonoBehaviour, IEnemySpawner
{

    [SerializeField]
    GameObject LargeZombie;


    public BaseEnemy SpawnEnemy()
    {
        GameObject zom = Instantiate(LargeZombie, transform);
        return zom.GetComponent<BaseEnemy>();
    }


}
