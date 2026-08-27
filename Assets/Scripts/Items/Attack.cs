using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    public bool canAttack = false;

    // 添加一个状态标记，防止在 0.5 秒内被多帧重复调用 Invoke
    private bool isAttacking = false;

    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        // 只有当接收到攻击指令，并且当前没有正在执行攻击时，才触发
        if (canAttack && !isAttacking)
        {
            isAttacking = true;
            Invoke("AttackPlayer", 0.2f);
        }
    }

    private void AttackPlayer()
    {
        // 攻击动作执行
        anim.SetTrigger("Attack");

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player.Instance.Hurt(5);
        // 攻击完成后，重置状态，以便下一次碰撞能再次触发
        canAttack = false;
        isAttacking = false;
    }


}
