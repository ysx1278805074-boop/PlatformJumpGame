using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostingTrail : MonoBehaviour
{
    SpriteRenderer spr;

    public GameObject ghost;

    public float ghostDelay;

    void Awake ()
    {
        spr = GetComponentInChildren<SpriteRenderer>();
    }

    public IEnumerator Ghost ()
    {
        while (true)
        {
            Instantiate(ghost, transform.position, Quaternion.identity).GetComponent<SpriteRenderer>().sprite = spr.sprite;
            yield return new WaitForSeconds(ghostDelay);
        }
    }
}
