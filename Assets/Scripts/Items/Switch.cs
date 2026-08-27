using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Switch : MonoBehaviour
{
    public Sprite[] sprites; // 存储开关的两种状态的精灵
    public GameObject fKey;

    private Player player;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // 只要玩家在区域内，并且按下了 F 键，就调用翻转方法
        if (player != null && Input.GetKeyDown(KeyCode.F))
        {
            player.ChangeToUp();
            spriteRenderer.sprite = sprites[1]; // 切换到按下状态的精灵
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 玩家进入开关区域，记录引用
            player = collision.GetComponent<Player>();
            fKey.SetActive(true); // 显示提示按键
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 玩家离开开关区域，清空引用
            player = null;
            fKey.SetActive(false); // 隐藏提示按键
        }
    }
}
