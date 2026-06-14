using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : KitchenObjectHolder
{
    public static Player Instance { get; private set; }
    
    // 控制动画播放、
    public bool IsWalking
    {
        get => isWalking;
        set => isWalking = value;
    }

    [Header("自身属性")]
    [SerializeField] private GameInput gameInput;

    [SerializeField] private LayerMask counterLayerMask;

    [Header("移动参数")]
    [SerializeField] private int moveSpeed = 7;

    [SerializeField] private float rotateSpeed = 12;

    private BaseCounter SelectedCounter;
    private bool isWalking;
    
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction; // 注册交互事件，玩家按下交互按键就会触发
        gameInput.OnOperateAction += GameInput_OnOperateAction;
    }

    // 交互（拿起/放下食材）
    private void GameInput_OnInteractAction(object sender, EventArgs e)
    {
        SelectedCounter?.Interact(this);
    }

    // 操作（切菜）
    private void GameInput_OnOperateAction(object sender, EventArgs e)
    {
        SelectedCounter?.Operate(this);
    }


    private void Update()
    {
        HandleInteraction();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    /// <summary>
    /// 处理移动，更新朝向，刷新isWalking
    /// </summary>
    private void HandleMovement()
    {
        Vector3 direction = gameInput.GetMovementDirectionNormalized();
        // 移动
        transform.position += direction * (Time.deltaTime * moveSpeed);
        if (direction != Vector3.zero)
        {
            // Slerp：两向量间球面插值   Lerp：两坐标间点插值
            // 调整游戏对象的前方与玩家输入的方向同步
            transform.forward = Vector3.Slerp(transform.forward, direction, Time.deltaTime * rotateSpeed);
        }

        isWalking = direction != Vector3.zero;
    }

    /// <summary>
    /// 选择 Counter 柜台
    /// </summary>
    private void HandleInteraction()
    {
        // 射线判断前方是否有物体
        if (Physics.Raycast(transform.position + new Vector3(0f, 0.1f, 0), transform.forward, out RaycastHit hitInfo,
                2f, counterLayerMask))
        {
            // 判断是否有 Counter 组件
            if (hitInfo.transform.TryGetComponent<BaseCounter>(out BaseCounter counter))
            {
                SetSelectCounter(counter);
            }
            else
            {
                SetSelectCounter(null);
            }
        }
        else
        {
            SetSelectCounter(null);
        }
    }

    // 调整选中的柜台
    public void SetSelectCounter(BaseCounter counter)
    {
        if (counter != SelectedCounter)
        {
            SelectedCounter?.CancelSelect(); // 取消上一个选中的高亮
            counter?.SelectCounter(); // 设置新选中的高亮
            this.SelectedCounter = counter;
        }
    }

    // 调试线
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        // 坐标是坐标，向量是向量
        Gizmos.DrawLine(transform.position + new Vector3(0f, 0.1f, 0),
            transform.position + new Vector3(0f, 0.1f, 0) + transform.forward * 2f);
    }
}