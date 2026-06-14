using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public static SettingsUI Instance { get; private set; }

    [Header("控件组件")]
    [SerializeField] private GameObject uiParent;
    [SerializeField] private Slider soundSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Button closeButton;

    [Header("快捷键Button")]
    [SerializeField] private Button upKeyButton;
    [SerializeField] private Button downKeyButton;
    [SerializeField] private Button leftKeyButton;
    [SerializeField] private Button rightKeyButton;
    [SerializeField] private Button interactKeyButton;
    [SerializeField] private Button operateKeyButton;
    [SerializeField] private Button pauseKeyButton;

    [Header("快捷键Text")]
    [SerializeField] private TextMeshProUGUI upKeyText;
    [SerializeField] private TextMeshProUGUI downKeyText;
    [SerializeField] private TextMeshProUGUI leftKeyText;
    [SerializeField] private TextMeshProUGUI rightKeyText;
    [SerializeField] private TextMeshProUGUI interactKeyText;
    [SerializeField] private TextMeshProUGUI operateKeyText;
    [SerializeField] private TextMeshProUGUI pauseKeyText;
    [SerializeField] public GameObject rebindingHint;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Hide();
        UpdateVisual();
        // 更新UI数据但不调用OnChange方法
        soundSlider.SetValueWithoutNotify(SoundManager.Instance.GetVolume());
        musicSlider.SetValueWithoutNotify(MusicManager.Instance.GetVolume());
        soundToggle.SetIsOnWithoutNotify(SoundManager.Instance.GetIsOpen());
        musicToggle.SetIsOnWithoutNotify(MusicManager.Instance.GetIsOpen());

        // 功能控件监听
        closeButton.onClick.AddListener(Hide);
        soundSlider.onValueChanged.AddListener(SetSoundVolume);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        soundToggle.onValueChanged.AddListener(toggleSound);
        musicToggle.onValueChanged.AddListener(toggleMusic);

        // 按键绑定按钮的监听
        upKeyButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.Bindings.Up);
        });
        downKeyButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.Bindings.Down);
        });
        leftKeyButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.Bindings.Left);
        });
        rightKeyButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.Bindings.Right);
        });
        interactKeyButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.Bindings.Interact);
        });
        operateKeyButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.Bindings.Operate);
        });
        pauseKeyButton.onClick.AddListener(() =>
        {
            ReBinding(GameInput.Bindings.Pause);
        });
    }

    private void toggleMusic(bool isOpen)
    {
        MusicManager.Instance.ToggleMusic(isOpen);
    }

    private void toggleSound(bool isOpen)
    {
        SoundManager.Instance.ToggleSound(isOpen);
    }

    private void SetMusicVolume(float volume)
    {
        MusicManager.Instance.ChangeVolume(volume);
    }

    private void SetSoundVolume(float volume)
    {
        SoundManager.Instance.ChangeVolume(volume);
    }

    public void Show()
    {
        uiParent.SetActive(true);
    }

    public void Hide()
    {
        uiParent.SetActive(false);
    }

    public void UpdateVisual()
    {
        upKeyText.text = GameInput.Instance.GetBindingDisplayString(GameInput.Bindings.Up);
        downKeyText.text = GameInput.Instance.GetBindingDisplayString(GameInput.Bindings.Down);
        leftKeyText.text = GameInput.Instance.GetBindingDisplayString(GameInput.Bindings.Left);
        rightKeyText.text = GameInput.Instance.GetBindingDisplayString(GameInput.Bindings.Right);
        interactKeyText.text = GameInput.Instance.GetBindingDisplayString(GameInput.Bindings.Interact);
        operateKeyText.text = GameInput.Instance.GetBindingDisplayString(GameInput.Bindings.Operate);
        pauseKeyText.text = GameInput.Instance.GetBindingDisplayString(GameInput.Bindings.Pause);
    }

    private void ReBinding(GameInput.Bindings bindingType)
    {
        print("开始绑定");
        rebindingHint.SetActive(true);
        GameInput.Instance.ReBinding(bindingType, () =>
        {
            UpdateVisual();
            rebindingHint.SetActive(false);
            print("绑定完成");
        });
    }
}