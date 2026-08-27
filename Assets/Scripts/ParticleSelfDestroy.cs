using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleSelfDestroy : MonoBehaviour
{
    void Awake()
    {
        GetComponent<SpriteRenderer>().material.SetFloat("_StartTime", Time.time);
        Destroy(gameObject, 1f);
    }
}
