using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class TestMixerParam : MonoBehaviour
{
    public AudioMixer mixer;

    void Start()
    {
        // 把你从面板复制的名称粘贴在这里测试
        string paramName = "Master Volume";

        bool success = mixer.SetFloat(paramName, -6f);
        Debug.Log($"尝试设置参数【{paramName}】 是否成功：{success}");
    }
}
