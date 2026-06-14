using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerCounter : BaseCounter
{
    [Header("自身属性")]
    [SerializeField] private KitchenObjectSO kitchenObjectSO; // 柜台上生成的食材数据对象
    [SerializeField] private ContainerCounterVisual containerCounterVisual;

    public override void Interact(Player player)
    {
        // 玩家手上拿着有东西，不是空的
        if (player.IsHaveKitchenObject()) return;

        CreateKitchenObject(kitchenObjectSO.prefab); // 创建食材
        TransferKitchenObject(this, player); // 转移到手上
        containerCounterVisual.PlayOpen(); // 播放打开动画
    }
}