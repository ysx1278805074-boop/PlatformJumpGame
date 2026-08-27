using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    
    public static AudioManager Instance { get; private set; }
    public AudioMixer audioMixer;
    public AudioMixerSnapshot mainSnapshot;

    public float masterVolume { get; private set; }
    private const string MasterVolumeKey = "MasterVolume";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 读取存档
        masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);

        SceneManager.sceneLoaded += OnSceneLoaded;

        // 延迟一帧执行，避开混音器初始化时序冲突
        Invoke(nameof(InitAudioMixer), 0.02f);
    }

    void InitAudioMixer()
    {
        if (mainSnapshot != null)
        {
            // 关闭快照对参数的控制
            mainSnapshot.TransitionTo(0f);
        }
        ApplyVolumeToMixer();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyVolumeToMixer();
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        ApplyVolumeToMixer();
        PlayerPrefs.SetFloat(MasterVolumeKey, masterVolume);
        PlayerPrefs.Save();
    }

    private void ApplyVolumeToMixer()
    {
        if (masterVolume <= 0f)
        {
            audioMixer.SetFloat("Master Volume", -80f);
            return;
        }
        float linearValue = Mathf.Max(masterVolume, 0.0001f);
        float dbValue = Mathf.Log10(linearValue) * 20f;
        audioMixer.SetFloat("Master Volume", dbValue);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
