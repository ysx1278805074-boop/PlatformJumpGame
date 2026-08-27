using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerBoxSpawn : MonoBehaviour
{
    public GameObject spawnObject;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (spawnObject .GetComponent<SpawnObject>() != null)
            {
                spawnObject.GetComponent<SpawnObject>().AttackAnim();
            }
        }
    }
}
