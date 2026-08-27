using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BGM : MonoBehaviour
{
    [Header("音量滑块")]
    public Slider masterSlider;

    private bool isSyncing;

    // 面板激活时触发（每次打开面板都会执行）
    private void OnEnable()
    {
        if (AudioManager.Instance == null) return;

        // 标记正在同步，避免触发Slider回调循环
        isSyncing = true;
        // 从全局管理器读取真实音量，刷新滑块，解决显示重置问题
        masterSlider.value = AudioManager.Instance.masterVolume;
        isSyncing = false;
    }

    // Slider绑定的回调方法 OnValueChanged
    public void OnSliderValueChange(float value)
    {
        // 如果只是同步UI，不执行修改逻辑
        if (isSyncing) return;

        AudioManager.Instance.SetMasterVolume(value);
    }

    public void SetMinSound()
    {
        masterSlider.value = 0f;
    }

    public void SetMaxSound()
    {
        masterSlider.value = 1f;
    }
}
