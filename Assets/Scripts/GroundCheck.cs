using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            Player player = GetComponentInParent<Player>();
            if (player != null)
            {
                player.isGrounded = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            Player player = GetComponentInParent<Player>();
            if (player != null)
            {
                player.isGrounded = false;
            }
        }
    }
}
