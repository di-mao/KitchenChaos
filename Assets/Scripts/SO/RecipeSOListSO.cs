using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class RecipeSOListSO : ScriptableObject
{
    // 一个个食材(KitchenObject)组成食谱 (RecipeSO)，一个个食谱组成食谱列表，一个盘子可装一个食谱进行比对
    public List<RecipeSO> recipeSoList;
}