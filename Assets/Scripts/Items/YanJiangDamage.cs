using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YanJiangDamage : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player.Instance.Hurt(5);
        }
    }
}
