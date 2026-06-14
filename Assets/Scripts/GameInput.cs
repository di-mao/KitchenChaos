using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public const string GAMEINPUT_BINDINGS = "GameInputBindings";
    public event EventHandler OnInteractAction; // 暴露一个公开的事件，交互只需订阅这里
    public event EventHandler OnOperateAction;
    public event EventHandler OnPauseAction;
    private GameControl gameControl;

    public enum Bindings
    {
        Up,
        Down,
        Right,
        Left,
        Interact,
        Operate,
        Pause
    }

    private void Awake()
    {
        // 重新加载场景时会再次执行
        Instance = this;
        gameControl = new GameControl();
        if (PlayerPrefs.HasKey(GAMEINPUT_BINDINGS))
        {
            gameControl.LoadBindingOverridesFromJson(PlayerPrefs.GetString(GAMEINPUT_BINDINGS));
        }
        gameControl.Player.Enable(); // 启用Action Maps
        gameControl.Player.Interact.performed += Interact_Performed; // 玩家按下交互按键就会触发 OnInteractAction 事件
        gameControl.Player.Operate.performed += Operate_Performed;
        gameControl.Player.Pause.performed += Pause_Performed;
    }
    
    private void OnDestroy()
    {
        // 防止再次加载场景时事件被注册2次以上，所以要取消注册
        gameControl.Player.Interact.performed -= Interact_Performed;
        gameControl.Player.Operate.performed -= Operate_Performed;
        gameControl.Player.Pause.performed -= Pause_Performed;
        gameControl.Dispose();
    }

    private void Pause_Performed(InputAction.CallbackContext obj)
    {
        OnPauseAction?.Invoke(this, EventArgs.Empty);
    }

    // 执行操作（切菜）
    private void Operate_Performed(InputAction.CallbackContext obj)
    {
        OnOperateAction?.Invoke(this, EventArgs.Empty);
    }

    // 执行互动
    private void Interact_Performed(InputAction.CallbackContext obj)
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    public void ReBinding(Bindings bindingsType, Action onComplete)
    {
        gameControl.Player.Disable();
        InputAction inputAction = null;
        int index = -1;
        switch (bindingsType)
        {
            case Bindings.Up:
                inputAction = gameControl.Player.Move;
                index = 1;
                break;
            case Bindings.Down:
                inputAction = gameControl.Player.Move;
                index = 2;
                break;
            case Bindings.Left:
                inputAction = gameControl.Player.Move;
                index = 3;
                break;
            case Bindings.Right:
                inputAction = gameControl.Player.Move;
                index = 4;
                break;
            case Bindings.Interact:
                inputAction = gameControl.Player.Interact;
                index = 0;
                break;
            case Bindings.Operate:
                inputAction = gameControl.Player.Operate;
                index = 0;
                break;
            case Bindings.Pause:
                inputAction = gameControl.Player.Pause;
                index = 0;
                break;
            default:
                break;
        }
        // 绑定按键
        inputAction.PerformInteractiveRebinding(index).OnComplete(callback =>
        {
            callback.Dispose();
            gameControl.Player.Enable();
            onComplete?.Invoke();
            PlayerPrefs.SetString(GAMEINPUT_BINDINGS, gameControl.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        }).Start();
        
    }

    /// <summary>
    /// 获取玩家控制器输入的方向，不移动时为zero向量。
    /// </summary>
    /// <returns>玩家输入方向的单位向量</returns>
    public Vector3 GetMovementDirectionNormalized()
    {
        Vector2 inputVector2 = gameControl.Player.Move.ReadValue<Vector2>();
        Vector3 direction = new Vector3(inputVector2.x, 0, inputVector2.y);
        return direction.normalized;
    }

    /// <summary>
    /// 获取按键绑定的字符串展示
    /// </summary>
    /// <param name="bindingType"></param>
    /// <returns></returns>
    public string GetBindingDisplayString(Bindings bindingType)
    {
        switch (bindingType)
        {
            case Bindings.Up:
                return gameControl.Player.Move.bindings[1].ToDisplayString();
            case Bindings.Down:
                return gameControl.Player.Move.bindings[2].ToDisplayString();
            case Bindings.Left:
                return gameControl.Player.Move.bindings[3].ToDisplayString();
            case Bindings.Right:
                return gameControl.Player.Move.bindings[4].ToDisplayString();
            case Bindings.Interact:
                return gameControl.Player.Interact.bindings[0].ToDisplayString();
            case Bindings.Operate:
                return gameControl.Player.Operate.bindings[0].ToDisplayString();
            case Bindings.Pause:
                return gameControl.Player.Pause.bindings[0].ToDisplayString();
            default:
                return "/";
        }
    }
}