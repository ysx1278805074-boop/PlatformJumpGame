using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObject : MonoBehaviour
{
    public GameObject spawnPrefab;
    public Transform startPosition;
    public float lifetime = 2f;

    private int attackCount = 1;

    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void AttackAnim()
    {
        if (attackCount > 0)
        {
            anim.SetTrigger("Attack");
            attackCount--;
        }
    }

    public void Spawn()
    {
        GameObject spawnOb = Instantiate(spawnPrefab, startPosition.position, startPosition.rotation);
        Destroy(spawnOb, lifetime);
    }
}

