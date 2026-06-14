using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    [SerializeField] private AudioClipRefsSO audioClipRefsSo;
    private const string SOUNDMANAGER_VOLUME = "SoundManager_Volume";
    private const string SOUNDMANAGER_ISOPEN = "SoundManager_IsOpen";
    [SerializeField] private float volume = 0.5f; // 用户控制的音量
    private bool isOpenSound = true; // 是否开启音效

    public float GetVolume() => volume;
    public bool GetIsOpen() => isOpenSound;

    private void Awake()
    {
        Instance = this;
        LoadSoundVolume();
    }

    private void Start()
    {
        OrderManager.Instance.OnRecipeFailed += OrderManager_OnRecipeFailed;
        OrderManager.Instance.OnRecipeSucceed += OrderManager_OnRecipeSucceed;
        CuttingCounter.OnCut += CuttingCounter_OnCut;
        KitchenObjectHolder.OnDorp += KitchenObjectHolder_OnDorp;
        KitchenObjectHolder.OnPickUp += KitchenObjectHolder_OnPickUp;
        TrashCounter.OnObjectTrashed += TrashCounter_OnObjectTrashed;
    }

    private void TrashCounter_OnObjectTrashed(object sender, EventArgs e)
    {
        PlaySound(audioClipRefsSo.trash);
    }

    private void KitchenObjectHolder_OnPickUp(object sender, EventArgs e)
    {
        PlaySound(audioClipRefsSo.objectPickup);
    }

    private void KitchenObjectHolder_OnDorp(object sender, EventArgs e)
    {
        PlaySound(audioClipRefsSo.objectDrop);
    }

    private void CuttingCounter_OnCut(object sender, EventArgs e)
    {
        PlaySound(audioClipRefsSo.chop);
    }

    private void OrderManager_OnRecipeSucceed(object sender, EventArgs e)
    {
        PlaySound(audioClipRefsSo.deliverySuccess);
    }

    private void OrderManager_OnRecipeFailed(object sender, EventArgs e)
    {
        PlaySound(audioClipRefsSo.deliveryFail);
    }

    public void PlayWarningSound()
    {
        PlaySound(audioClipRefsSo.warning);
    }
    
    public void PlayCountDown()
    {
        PlaySound(audioClipRefsSo.warning);
    }

    public void PlayStepSound(float volumeMultiplier)
    {
        PlaySound(audioClipRefsSo.footstep, volumeMultiplier);
    }

    private void PlaySound(AudioClip[] clips, float volumeMultiplier = .1f)
    {
        PlaySound(clips, Camera.main.transform.position, volumeMultiplier);
    }

    private void PlaySound(AudioClip[] clips, Vector3 position, float volumeMultiplier = .1f)
    {
        if (volume == 0 || !isOpenSound) return;
        int index = Random.Range(0, clips.Length);
        AudioSource.PlayClipAtPoint(clips[index], position, volumeMultiplier * volume);
    }

    public void ChangeVolume(float volume)
    {
        this.volume = volume;
        SaveSoundVolume();
    }

    public void ToggleSound(bool isOpen)
    {
        this.isOpenSound = isOpen;
        SaveSoundVolume();
    }

    private void SaveSoundVolume()
    {
        PlayerPrefs.SetFloat(SOUNDMANAGER_VOLUME, volume);
        PlayerPrefs.SetInt(SOUNDMANAGER_ISOPEN, isOpenSound ? 1 : 0); // 1 为 true，0为 false
    }

    private void LoadSoundVolume()
    {
        volume = PlayerPrefs.GetFloat(SOUNDMANAGER_VOLUME, volume);
        isOpenSound = PlayerPrefs.GetInt(SOUNDMANAGER_ISOPEN, isOpenSound ? 1 : 0) == 1;
    }
}