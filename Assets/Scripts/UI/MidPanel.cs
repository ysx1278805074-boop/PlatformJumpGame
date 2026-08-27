using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MidPanel : MonoBehaviour
{
    public GameObject infoPanel;

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f; // ª÷∏¥”Œœ∑
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f; // ª÷∏¥”Œœ∑
    }

    public void Continue()
    {
        Time.timeScale = 1f; // ª÷∏¥”Œœ∑
        gameObject.SetActive(false); // “˛≤ÿ‘›Õ£√Ê∞Â
    }

    public void NextLevel()
    {
        if (SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings)
        {
            Time.timeScale = 1f; // ª÷∏¥”Œœ∑
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ClosePanel()
    {
        Time.timeScale = 1f; // ª÷∏¥”Œœ∑
        infoPanel.SetActive(false); // “˛≤ÿ√Ê∞Â
    }
}
