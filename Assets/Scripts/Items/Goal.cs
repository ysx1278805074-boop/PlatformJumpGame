using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Cinemachine.DocumentationSortingAttribute;

public class Goal : MonoBehaviour
{
    public GameObject winPanel;
    public LevelSO levelSO;

    private Animator anim;
    private AudioSource winSound;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        winSound = GetComponent<AudioSource>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && Player.Instance.haveKey)
        {
            GameWin();
        }
    }

    private void GameWin()
    {
        anim.SetTrigger("Goal");


        if (SceneManager.GetActiveScene().buildIndex -1 < levelSO.isLock.Length)
        {
            levelSO.isLock[SceneManager.GetActiveScene().buildIndex - 1] = false;
        }

        // 播放胜利音效
        winSound.Play();
        // 弹出胜利UI界面
        Invoke("ShowWinUIPanel", 1f);

    }

    private void ShowWinUIPanel()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f; // 暂停游戏
    }
}
