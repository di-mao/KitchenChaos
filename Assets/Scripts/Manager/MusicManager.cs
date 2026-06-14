using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    private AudioSource audioSource;
    private float originalVolume = 1; // 原声音大小
    [SerializeField] private float volume = 0.5f; // 用户可以设置的声音大小
    private bool isOpenMusic = true;    // 是否开启音乐
    private const string MUSICMANAGER_VOLUME = "MusicManager_Volume";
    private const string MUSICMANAGER_ISOPEN = "MusicManager_IsOpen";
    
    public float GetVolume() => volume;
    public bool GetIsOpen() => isOpenMusic;

    private void Awake()
    {
        Instance = this;
        LoadMusicVolume();
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateVolume();
    }

    public void UpdateVolume()
    {
        if (volume == 0 || !isOpenMusic)
            audioSource.enabled = false;
        else
        {
            audioSource.enabled = true;
            audioSource.volume = originalVolume * volume;
        }
    }
    
    public void ChangeVolume(float volume)
    {
        print(volume);
        this.volume = volume;
        UpdateVolume();
        SaveMusicVolume();
    }

    public void ToggleMusic(bool isOpen)
    {
        isOpenMusic = isOpen;
        UpdateVolume();
        SaveMusicVolume();
    }
    
    private void SaveMusicVolume()
    {
        PlayerPrefs.SetFloat(MUSICMANAGER_VOLUME, volume);
        PlayerPrefs.SetInt(MUSICMANAGER_ISOPEN, isOpenMusic ? 1 : 0); // 1 为 true，0为 false
    }

    private void LoadMusicVolume()
    {
        volume = PlayerPrefs.GetFloat(MUSICMANAGER_VOLUME, volume);
        isOpenMusic = PlayerPrefs.GetInt(MUSICMANAGER_ISOPEN, isOpenMusic ? 1 : 0) == 1;
    }
}