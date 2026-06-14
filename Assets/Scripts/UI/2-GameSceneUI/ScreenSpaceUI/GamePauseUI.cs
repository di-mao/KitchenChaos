using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePauseUI : MonoBehaviour
{
    [SerializeField] private GameObject uiParent;
    [SerializeField] private Button resumButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button settingButton;
    
    private void Start()
    {
        Hide();
        GameManager.Instance.OnGamePaused += GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnPaused += GameManager_OnGameUnPaused;
        resumButton.onClick.AddListener(() =>
        {
            GameManager.Instance.ToggleGamePause();
        });
        menuButton.onClick.AddListener(() =>
        {
            SceneLoader.Load(SceneLoader.Scene.GameMenuScene);
        });
        settingButton.onClick.AddListener(() =>
        {
            SettingsUI.Instance.Show();
        });
    }

    // 取消暂停时触发
    private void GameManager_OnGameUnPaused(object sender, EventArgs e)
    {
        Hide();
    }

    // 进入暂停时触发
    private void GameManager_OnGamePaused(object sender, EventArgs e)
    {
        Show();
    }

    public void Show()
    {
        uiParent.SetActive(true);
    }

    public void Hide()
    {
        uiParent.SetActive(false);
    }
}
