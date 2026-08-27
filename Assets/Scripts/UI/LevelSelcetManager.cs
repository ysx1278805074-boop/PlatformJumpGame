using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelSelcetManager : MonoBehaviour
{
    public static LevelSelcetManager Instance;
    public LevelSO levelSO;
    public LevelSelect levelSelect;

    private void Awake()
    {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        levelSelect.ShowLevelList(levelSO);
    }

    public void SetSelectedLevel(int levelID)
    {
        levelSO.selectedLevelID = levelID;
    }
}
