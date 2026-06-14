using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StoveRecipe
{
    public KitchenObjectSO input;
    public KitchenObjectSO output;
    public float fryingMaxTime;
}

[CreateAssetMenu()]
public class FryingRecipeListSO : ScriptableObject
{
    public List<StoveRecipe> list;
    
    public bool TryGetFryingRecipe(KitchenObjectSO input, out StoveRecipe stoveRecipe)
    {
        foreach (StoveRecipe recipe in list)
        {
            if (recipe.input == input)
            {
                stoveRecipe = recipe;
                return true;
            }
        }
        stoveRecipe = null;
        return false;
    }
}


