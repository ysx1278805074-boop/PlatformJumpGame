using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    public LevelUI[] levelUIList;

    public void ShowLevelList(LevelSO levelArray)
    {
        UpdateLevelUIList(levelArray);
    }

    public void UpdateLevelUIList(LevelSO levelArray)
    {
        for (int i = 0; i < levelArray.isLock.Length; i++)
        {
            levelUIList[i].Show(levelArray.isLock[i], this, i + 1);
        }
    }

    public void OnLevelButtonClick(int levelID)
    {
        LevelSelcetManager.Instance.SetSelectedLevel(levelID);
        SceneManager.LoadScene(levelID + 1);
        Time.timeScale = 1;
    }
}
