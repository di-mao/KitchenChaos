using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenObjectHolder : MonoBehaviour
{
    [Header("持有者 父类属性")]
    [SerializeField] private Transform holderPoint; // 持有厨房物品的点

    private KitchenObject kitchenObject; // 当前持有的厨房物品

    public static event EventHandler OnDorp;
    public static event EventHandler OnPickUp;

    public bool IsHaveKitchenObject()
    {
        return kitchenObject != null;
    }

    // 转移厨房物品
    public void TransferKitchenObject(KitchenObjectHolder originHolder, KitchenObjectHolder targetHolder)
    {
        if (originHolder.GetOwnKitchenObject() == null)
        {
            print("转移失败，源没有厨房物品");
            return;
        }

        if (targetHolder.GetOwnKitchenObject() != null)
        {
            print("转移失败，目标有厨房物品");
            return;
        }

        targetHolder.AddKitchenObject(originHolder.kitchenObject);
        originHolder.ClearKitchenObject();
    }

    /// <summary>
    /// 添加厨房物品。将厨房物品移动到自己的持有点，并添加引用
    /// </summary>
    /// <param name="kitchenObject">要添加的厨房物品</param>
    public void AddKitchenObject(KitchenObject kitchenObject)
    {
        kitchenObject.transform.SetParent(holderPoint);
        SetOwnKitchenObject(kitchenObject);
    }


    // 获取自身的厨房物品
    public KitchenObject GetOwnKitchenObject()
    {
        return kitchenObject;
    }

    public KitchenObjectSO GetOwnKitchenObjectSo()
    {
        return kitchenObject.GetKitchenObjectSo();
    }

    // 设置身上厨房物品
    public void SetOwnKitchenObject(KitchenObject kitchenObject)
    {
        if (this.kitchenObject != kitchenObject && kitchenObject != null && this is BaseCounter)
        {
            OnDorp?.Invoke(this, EventArgs.Empty);
        }
        else if (this.kitchenObject != kitchenObject && kitchenObject != null && this is Player)
        {
            OnPickUp?.Invoke(this, EventArgs.Empty);
        }

        this.kitchenObject = kitchenObject;
        kitchenObject.transform.localPosition = Vector3.zero;
    }

    // 获取持有点
    public Transform GetHolderPoint()
    {
        return holderPoint;
    }

    // 清除食材。清除引用
    public void ClearKitchenObject()
    {
        this.kitchenObject = null;
    }

    // 创建食材
    public void CreateKitchenObject(GameObject kitchenObjectPrefab)
    {
        KitchenObject kitchenObject = Instantiate(kitchenObjectPrefab, GetHolderPoint()).GetComponent<KitchenObject>();
        SetOwnKitchenObject(kitchenObject);
    }

    // 销毁手上的食材
    public void DestroyKitchenObject()
    {
        Destroy(kitchenObject.gameObject);
        ClearKitchenObject();
    }
    
    public static void ClearStaticData()
    {
        OnDorp = null;
        OnPickUp = null;
    }
}