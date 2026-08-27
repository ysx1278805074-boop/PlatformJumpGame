using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerArea : MonoBehaviour
{
    public GameObject attacker;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (attacker.GetComponent<Attack>() != null)
            {
                attacker.GetComponent<Attack>().canAttack = true;
            }
        }
    }
}
