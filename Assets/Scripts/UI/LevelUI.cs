using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{
    public GameObject levelName;

    private LevelSelect levelSelect;
    private int levelID;

    public void Show(bool isLock, LevelSelect levelSelect, int levelID)
    {
        this.levelSelect = levelSelect;
        this.levelID = levelID;
        if (isLock)
        {
            levelName.SetActive(false);
            GetComponent<Button>().enabled = false;
        }
        else
        {
            levelName.SetActive(true);
            GetComponent<Button>().enabled = true;
        }
    }

    public void OnClick()
    {
        levelSelect.OnLevelButtonClick(levelID);
    }
}
