using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseCounter : KitchenObjectHolder
{
    [Header("基础柜台 父类属性")]
    [SerializeField] private GameObject highlightCounter; // 自身的高亮状态柜台（高亮/普通之前切换来表示选中）
    
    // 交互。拿起/放下食材
    public virtual void Interact(Player player)
    {
        Debug.LogWarning("交互方法没有重写");
    }

    // 操作。切菜
    public virtual void Operate(Player player)
    {
    }
    
    // 高亮显示
    public void SelectCounter()
    {
        highlightCounter.SetActive(true);
    }

    // 取消高亮显示
    public void CancelSelect()
    {
        highlightCounter.SetActive(false);
    }
}
