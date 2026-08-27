using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    [HideInInspector] public Collider2D col;
    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public Animator anim;

    virtual protected void Awake()
    {
        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    virtual public Vector2 CalculateMovement(Vector2 velocity, Vector2 direction, float speed, float aceleration = 0.2f, float friction = 0.8f)
    {
        if (direction.magnitude * speed >= velocity.magnitude - 0.05f && direction.magnitude != 0)
        {
            velocity = Vector2.ClampMagnitude(velocity + (direction * speed * aceleration),  speed);
        }
        else if (velocity.sqrMagnitude > 0.01f * 0.01f)
        {
            velocity *= friction;
        }
        else
        {
            velocity = new Vector2(0,0);
        }

        return velocity;
    }
}
