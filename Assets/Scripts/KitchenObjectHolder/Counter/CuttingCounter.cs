using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounter : BaseCounter
{
    [Header("自己的属性")]
    [SerializeField] private CuttingRecipeListSO cuttingRecipeList;

    [SerializeField] private ProgressBarUI progressBarUI;
    [SerializeField] private CuttingCounterVisual cuttingCounterVisual;
    private int cuttingCount = 0;

    public static event EventHandler OnCut;

    public override void Interact(Player player)
    {
        //玩家手上有食材
        if (player.IsHaveKitchenObject())
        {
            //当前柜台有食材
            if (IsHaveKitchenObject())
            {
                if (player.GetOwnKitchenObject()
                    .TryGetComponent<PlateKitchenObject>(out PlateKitchenObject plateKitchenObject))
                {
                    cuttingCount = 0; // 拿走食材，切菜次数归零
                    progressBarUI.Hide();
                    if (plateKitchenObject.AddKitchenObjectSo(GetOwnKitchenObjectSo())) // 柜台 -> 盘子
                    {
                        DestroyKitchenObject();
                    }
                }
            }
            // 当前柜台没食材，转移
            else
            {
                cuttingCount = 0; // 放上食材，切菜次数归零
                TransferKitchenObject(player, this); // 玩家 -> 柜台
            }
        }
        //玩家手上没食材
        else
        {
            //当前柜台有食材
            if (IsHaveKitchenObject())
            {
                cuttingCount = 0; // 拿走食材，切菜次数归零
                TransferKitchenObject(this, player); // 柜台 -> 玩家
                progressBarUI.Hide();
            }
        }
    }

    public override void Operate(Player player)
    {
        if (IsHaveKitchenObject())
        {
            // 根据柜台上的食材，获取对应食谱（切后数据、切菜次数）
            if (cuttingRecipeList.TryGetCuttingRecipe(GetOwnKitchenObjectSo(),
                    out CuttingRecipe cuttingRecipe))
            {
                Cut(); // 切一刀
                progressBarUI.UpdateProgress((float)cuttingCount / cuttingRecipe.cuttingCountMax);

                if (cuttingCount >= cuttingRecipe.cuttingCountMax)
                {
                    DestroyKitchenObject();
                    CreateKitchenObject(cuttingRecipe.output.prefab);
                    cuttingCount = 0;
                }
            }
        }
    }

    private void Cut()
    {
        cuttingCount++; // 切一刀
        cuttingCounterVisual.PlayCut();
        OnCut?.Invoke(this, EventArgs.Empty);
    }

    public new static void ClearStaticData()
    {
        OnCut = null;
    }
}