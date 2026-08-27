using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Setting : MonoBehaviour
{
    public GameObject settingPanel;
    
    public void OpenSettingPanel()
    {
        settingPanel.SetActive(true);
    }
}
