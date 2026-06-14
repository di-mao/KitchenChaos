using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter
{
    /*[Header("测试用的属性")]
    [SerializeField] protected ClearCounter transferTarget; // 厨房物品要转移的目标
    [SerializeField] private bool testing = false;

    // 测试转移
    private void Update()
    {
        if (testing && Input.GetMouseButtonDown(0))
        {
            TransferKitchenObject(this, transferTarget);
        }
    }*/

    // 交互
    public override void Interact(Player player)
    {
        //玩家手上有物品
        if (player.IsHaveKitchenObject())
        {
            // 玩家手上是盘子
            if (player.GetOwnKitchenObject()
                .TryGetComponent<PlateKitchenObject>(out PlateKitchenObject plateKitchenObject))
            {
                //当前柜台有食材
                if (IsHaveKitchenObject())
                {
                    //添加食材到盘子上
                    if (plateKitchenObject.AddKitchenObjectSo(GetOwnKitchenObjectSo()))
                    {
                        DestroyKitchenObject();
                    }
                }
                //当前柜台没物品
                else
                {
                    TransferKitchenObject(player, this);
                }
            }
            // 玩家手上是食材
            else
            {
                //玩家手上是食材，当前柜台有物品
                if (IsHaveKitchenObject())
                {
                    // 柜台上是盘子
                    if (GetOwnKitchenObject()
                        .TryGetComponent<PlateKitchenObject>(out plateKitchenObject))
                    {
                        if (plateKitchenObject.AddKitchenObjectSo(player.GetOwnKitchenObjectSo()))
                        {
                            player.DestroyKitchenObject();
                        }
                    }
                }
                // 玩家手上是食材，当前柜台没物品，转移
                else
                {
                    TransferKitchenObject(player, this); // 玩家 -> 柜台
                }
            }
        }
        //玩家手上没物品
        else
        {
            //当前柜台有食材
            if (IsHaveKitchenObject())
            {
                TransferKitchenObject(this, player); // 柜台 -> 玩家
            }
        }
    }
}