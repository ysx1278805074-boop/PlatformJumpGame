using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    public GameObject keyIcon;

    private AudioSource keySound;
    private SpriteRenderer sr;
    private Animator anim;

    private void Awake()
    {
        keySound = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            keyIcon.SetActive(true);
            Player.Instance.haveKey = true;
            anim.SetTrigger("GetKey");
            keySound.Play();
            Destroy(gameObject, 0.3f);
        }
    }
}
