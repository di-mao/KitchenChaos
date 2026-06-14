using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StoveCounter : BaseCounter
{
    [Header("自己的属性")]
    [SerializeField] private FryingRecipeListSO fryingRecipeList;

    [SerializeField] private FryingRecipeListSO burningRecipeList;
    [SerializeField] private StoveCounterVisual stoveCounterVisual;
    [SerializeField] private ProgressBarUI progressBarUI;
    [SerializeField] private AudioSource sound;
    private WarningControl warningControl;

    private StoveRecipe stoveRecipe;
    private float fryingTimer = 0;
    private StoveState state = StoveState.Idle;

    public enum StoveState
    {
        Idle,
        Frying,
        Burning
    }

    private void Start()
    {
        warningControl = GetComponent<WarningControl>();
    }

    private void Update()
    {
        switch (state)
        {
            case StoveState.Idle:
                break;
            case StoveState.Frying: // 煎炸
                fryingTimer += Time.deltaTime;
                progressBarUI.UpdateProgress(fryingTimer / stoveRecipe.fryingMaxTime);
                if (fryingTimer >= stoveRecipe.fryingMaxTime)
                {
                    DestroyKitchenObject();
                    CreateKitchenObject(stoveRecipe.output.prefab);
                    if (fryingRecipeList.TryGetFryingRecipe(GetOwnKitchenObjectSo(),
                            out StoveRecipe newFryingRecipe))
                    {
                        StartFrying(newFryingRecipe);
                    }
                    else if (burningRecipeList.TryGetFryingRecipe(GetOwnKitchenObjectSo(),
                                 out StoveRecipe burningRecipe))
                    {
                        StartBurning(burningRecipe);
                    }
                    else
                    {
                        TurnToIdle();
                    }
                }

                break;
            case StoveState.Burning: // 烧焦
                fryingTimer += Time.deltaTime;
                progressBarUI.UpdateProgress(fryingTimer / stoveRecipe.fryingMaxTime);
                float warningTimeNormalize = .5f;
                if (fryingTimer / stoveRecipe.fryingMaxTime > warningTimeNormalize)
                {
                    warningControl.ShowWarning();
                }

                if (fryingTimer >= stoveRecipe.fryingMaxTime)
                {
                    DestroyKitchenObject();
                    CreateKitchenObject(stoveRecipe.output.prefab);
                    TurnToIdle();
                }

                break;
        }
    }

    // 玩家与炉子交互
    public override void Interact(Player player)
    {
        //玩家手上有食材
        if (player.IsHaveKitchenObject())
        {
            // 玩家手上有食材，当前柜台没食材
            if (IsHaveKitchenObject() == false)
            {
                // 玩家手上有食材，当前柜台没食材，煎的食谱上有玩家手上的食材
                if (fryingRecipeList.TryGetFryingRecipe(player.GetOwnKitchenObjectSo(),
                        out StoveRecipe fryingRecipe))
                {
                    TransferKitchenObject(player, this); // 食材：玩家 -> 柜台
                    StartFrying(fryingRecipe);
                }
                // 玩家手上有食材，当前柜台没食材，烧焦的食谱上有玩家手上的食材
                else if (burningRecipeList.TryGetFryingRecipe(player.GetOwnKitchenObjectSo(),
                             out StoveRecipe burningRecipe))
                {
                    TransferKitchenObject(player, this); // 食材：玩家 -> 柜台
                    StartBurning(burningRecipe);
                }
            }
            // 当前柜台有食材
            else
            {
                // 玩家手上是盘子
                if (player.GetOwnKitchenObject()
                    .TryGetComponent<PlateKitchenObject>(out PlateKitchenObject plateKitchenObject))
                {
                    TurnToIdle();
                    if (plateKitchenObject.AddKitchenObjectSo(GetOwnKitchenObjectSo()))
                    {
                        DestroyKitchenObject();
                    }
                }
            }
        }
        //玩家手上没食材
        else
        {
            //玩家手上没食材，当前柜台有食材
            if (IsHaveKitchenObject())
            {
                TurnToIdle();
                TransferKitchenObject(this, player); // 柜台 -> 玩家
            }
        }
    }

    // 开始煎
    public void StartFrying(StoveRecipe stoveRecipe)
    {
        fryingTimer = 0;
        this.stoveRecipe = stoveRecipe;
        stoveCounterVisual.ShowStoveEffect();
        state = StoveState.Frying;
        sound.Play();
    }

    // 开始烧焦
    private void StartBurning(StoveRecipe burningRecipe)
    {
        fryingTimer = 0;
        this.stoveRecipe = burningRecipe;
        stoveCounterVisual.ShowStoveEffect();
        state = StoveState.Burning;
        sound.Play();
    }

    private void TurnToIdle()
    {
        warningControl.StopWarning();
        fryingTimer = 0;
        stoveCounterVisual.HideStoveEffect();
        progressBarUI.Hide();
        state = StoveState.Idle;
        sound.Pause();
    }
}