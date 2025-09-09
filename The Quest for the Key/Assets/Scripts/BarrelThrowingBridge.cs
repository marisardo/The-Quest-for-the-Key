using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using MoreMountains.Tools;
using MoreMountains.CorgiEngine;

public class BarrelThrowingBridge : MonoBehaviour
{
    public AnimTriggeredPathedProjectileSpawner projectileSpawner;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void animEventSpawn()
    {
        projectileSpawner.animEventSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
