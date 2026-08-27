using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public float runSpeed = 10.0f;
    public float walkSpeed = 5.0f;
    public bool isRight = true;
    public float jumpForce = 8.0f;
    public bool isGrounded = true;
    public float MaxHP = 20f;
    public float HP;
    public bool isDown = true;

    [SerializeField] public bool haveKey = false;
    public AudioClip footStepSound;
    public AudioClip dashSound;

    private float speed;
    private Vector2 movementVector;
    private float jumpGravity = 1.5f;
    private float fallGravity = 3.5f;
    private bool isVisualDown = true;

    [Header("冲刺设置")]
    private float dashStamina = 30f; // 冲刺消耗的体力值
    public float dashPower = 20f;    //冲刺力度
    public float dashDuration = 0.2f;//冲刺持续时间
    public float dashCooldownTime = 1.0f;//冷却时间
    private bool isDashing = false;
    private bool canDash = true;

    [Header("无敌设置")]
    private float invincibleDuration = 1.0f; // 无敌持续时间
    private bool isInvincible = false;

    [Header("体力设置")]
    public float stamina;
    public float maxStamina = 100f;
    private float staminaConsumptionRate = 20f; // 每秒消耗的体力值
    private float staminaRecoveryRate = 30f; // 每秒恢复的体力值
    private float timer = 0f;
    private float staminaRecoveryDelay = 3f; // 体力恢复延迟时间
    private bool canRun = true;

    public GameObject mainCamera;
    public Transform dashSmokePosition;
    public GameObject dashSmokePrefab;
    public Transform fallSmokePosition;
    public GameObject fallSmokePrefab;
    public GameObject losePanel;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private AudioSource audioS;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        audioS = GetComponent<AudioSource>();
    }

    // Start is called before the first frame update
    void Start()
    {
        rb.gravityScale = jumpGravity;
        stamina = maxStamina;
        HP = MaxHP;
    }

    // Update is called once per frame
    void Update()
    {
        if (HP <= 0)
        {
            movementVector.x = 0;
            return;
        }

        movementVector.x = Input.GetAxisRaw("Horizontal");

        // 如果处于颠倒状态，将水平输入反转
        if (!isVisualDown)
        {
            movementVector.x = -movementVector.x;
        }

        Idle();

        Run();

        Dash();

        Walk();

        if (isGrounded)
        {
            Jump();
        }

        Fall();

        if (isGrounded && isVisualDown != isDown)
        {
            isVisualDown = isDown;
        }

        Restart();
    }

    private void FixedUpdate()
    {
        // 如果正在冲刺，不执行基础的移动控制，将速度权完全交给冲刺逻辑
        if (isDashing)
        {
            rb.velocity = new Vector2((isRight ? 1 : -1) * dashPower, 0);
        }
        else
        {
            // 修复冲刺原地不动的问题：非冲刺状态才执行普通移动
            rb.velocity = new Vector2(movementVector.x * speed, rb.velocity.y);
        }
    }

    public void Restart()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            Time.timeScale = 1f; // 恢复游戏时间
        }
    }
    public void Idle()
    {
        if (movementVector.x == 0)
        {
            anim.SetBool("IsRunning", false);

            stamina += staminaRecoveryRate * Time.deltaTime;
            if (stamina >= maxStamina)
            {
                stamina = maxStamina;
            }
        }
    }

    public void Run()
    {
        if (canRun)
        {
            if (Mathf.Abs(movementVector.x) > 0.1f)
            {
                speed = runSpeed;
                // 正确扣除体力
                stamina -= staminaConsumptionRate * Time.deltaTime;
                if (stamina <= 0)
                {
                    stamina = 0;
                    canRun = false;
                }

                anim.SetBool("IsRunning", true);
                anim.SetBool("CanRun", true);

                if (movementVector.x > 0.1f && !isRight)
                {
                    Flip();
                }
                else if (movementVector.x < -0.1f && isRight)
                {
                    Flip();
                }
            }
        }
    }

    public void Walk()
    {
        if (!canRun)
        {
            speed = walkSpeed;
            anim.SetBool("CanRun", false);

            if (Mathf.Abs(movementVector.x) > 0.1f)
            {
                anim.SetBool("IsRunning", true);

                if (movementVector.x > 0.1f && !isRight)
                {
                    Flip();
                }
                else if (movementVector.x < -0.1f && isRight)
                {
                    Flip();
                }

                if (timer < staminaRecoveryDelay)
                {
                    timer += Time.deltaTime;
                }
                else
                {
                    stamina = maxStamina;
                    timer = 0f; // 重置计时器
                    canRun = true;
                }
            }
        }
    }

    private void Flip()
    {
        isRight = !isRight;
        
        Vector2 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;

        audioS.clip = footStepSound;
        audioS.Play();
    }

    private void Dash()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (!isDashing && stamina >= dashStamina && canDash)
            {
                isDashing = true;
                canDash = false;
                stamina -= dashStamina;
                anim.SetTrigger("Dash");

                audioS.clip = dashSound;
                audioS.Play();

                GameObject dashSmoke = Instantiate(dashSmokePrefab, dashSmokePosition.position, dashSmokePosition.rotation);
                if (isDown)
                {
                    dashSmoke.transform.localScale = new Vector3(isRight ? 2 : -2, 2, 1); // 根据角色朝向调整特效的缩放
                }
                else
                {
                    dashSmoke.transform.localScale = new Vector3(isRight ? 2 : -2, -2, 1); // 根据角色朝向调整特效的缩放
                }

                Destroy(dashSmoke, 0.5f); // 销毁特效，避免内存泄漏

                Invoke("StopDashing", dashDuration);
                Invoke("DashCoolDown", dashCooldownTime);
            }
        }
    }

    private void StopDashing()
    {
        isDashing = false;
    }

    private void DashCoolDown()
    {
        canDash = true;
    }

    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 根据当前重力方向决定跳跃方向
            float actualJumpForce = isDown ? jumpForce : -jumpForce;
            rb.velocity = new Vector2(rb.velocity.x, actualJumpForce);
            anim.SetTrigger("Jump");
            isGrounded = false;
            rb.gravityScale = isDown ? jumpGravity : -jumpGravity;
        }
    }

    private void Fall()
    {
        if (isDown)
        {
            // 正常重力：向下掉落（Y速度小于0）
            if (rb.velocity.y < -0.1f)
            {
                anim.SetBool("IsFalling", true);
                rb.gravityScale = fallGravity;

                if (isGrounded)
                {
                    GameObject fallSmoke = Instantiate(fallSmokePrefab, fallSmokePosition.position, fallSmokePosition.rotation);
                    fallSmoke.transform.localScale = new Vector3((float)0.5, (float)0.5, 1); // 设置特效的缩放比例
                    Destroy(fallSmoke, 0.5f); // 销毁特效，避免内存泄漏
                }
            }
            else
            {
                anim.SetBool("IsFalling", false);
            }
        }
        else
        {
            // 颠倒重力：向天花板掉落（Y速度大于0）
            if (rb.velocity.y > 0.1f)
            {
                anim.SetBool("IsFalling", true);
                rb.gravityScale = -fallGravity; // 施加向上的强下落重力
                if (isGrounded)
                {
                    GameObject fallSmoke = Instantiate(fallSmokePrefab, fallSmokePosition.position, fallSmokePosition.rotation);
                    fallSmoke.transform.localScale = new Vector3((float)0.5, (float)-0.5, 1); // 设置特效的缩放比例
                    Destroy(fallSmoke, 0.5f); // 销毁特效，避免内存泄漏
                }
            }
            else
            {
                anim.SetBool("IsFalling", false);
            }
        }
    }

    /// <summary>
    /// 转换重力模式为向上
    /// </summary>
    public void ChangeToUp()
    {
        if (isGrounded)
        {
            // 直接将布尔值反转
            isDown = !isDown;

            Vector2 scale = transform.localScale;

            if (isDown)
            {
                mainCamera.transform.rotation = Quaternion.Euler(0, 0, 0); // 恢复正常站立
                rb.gravityScale = jumpGravity;
                // 恢复正常站立
                scale.y = Mathf.Abs(scale.y);
                transform.rotation = Quaternion.Euler(0, 0, 0); // 确保角度归零
                rb.velocity = new Vector2(-rb.velocity.x, 0);
            }
            else
            {
                mainCamera.transform.rotation = Quaternion.Euler(0, 0, 180); // 旋转摄像机180度
                rb.gravityScale = -jumpGravity;
                // 实现上下颠倒
                scale.y = -Mathf.Abs(scale.y);
                transform.rotation = Quaternion.Euler(0, 0, 0); // 确保角度归零
                rb.velocity = new Vector2(rb.velocity.x, 0);
            }
            transform.localScale = scale;
        }
    }

    public void Hurt(float damage)
    {
        if (isInvincible)
        {
            return; // 如果处于无敌状态，直接返回，不扣血
        }
        isInvincible = true; // 确保玩家对象处于激活状态
        HP -= damage;
        rb.velocity = Vector2.zero;
        anim.SetTrigger("Hurt"); 
        Invoke("ResetInvincibility", invincibleDuration); // 设置无敌持续时间

        if (HP <= 0)
        {
            HP = 0;
            Die();
        }
    }

    private void ResetInvincibility()
    {
        isInvincible = false;
    }

    private void Die()
    {
        anim.SetTrigger("Death");
        rb.velocity = Vector2.zero;

        Invoke("ShowLosePanel", 1f); // 延迟1秒显示失败面板
        Invoke("DisablePlayerAnimator", 1f); // 延迟1秒禁用玩家控制

    }

    // 禁用玩家控制
    private void DisablePlayerAnimator()
    {
        anim.enabled = false;
    }

    private void ShowLosePanel()
    {
        losePanel.SetActive(true); // 显示失败面板
        Time.timeScale = 0f; // 暂停游戏
    }
}