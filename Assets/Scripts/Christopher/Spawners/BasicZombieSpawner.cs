using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicZombieSpawner : MonoBehaviour, IEnemySpawner
{

    [SerializeField]
    GameObject basicZombie;


    public BaseEnemy SpawnEnemy()
    {
        GameObject zom = Instantiate(basicZombie, transform);
        return zom.GetComponent<BaseEnemy>();
    }





}
