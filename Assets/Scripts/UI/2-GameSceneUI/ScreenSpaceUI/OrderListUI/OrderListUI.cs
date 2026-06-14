using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class OrderListUI : MonoBehaviour
{
    [SerializeField] private Transform recipeParent;
    [SerializeField] private RecipeUI recipeUITemplate;

    private void Start()
    {
        recipeUITemplate.gameObject.SetActive(false);
        OrderManager.Instance.OnRecipeSpawned += OrderManager_OnOrderSpawned;
        OrderManager.Instance.OnRecipeSucceed += OrderManager_OnOrderSucceed;
    }

    private void OrderManager_OnOrderSpawned(object sender, EventArgs e)
    {
        UpdateUI();
    }

    private void OrderManager_OnOrderSucceed(object sender, EventArgs e)
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        foreach (Transform child in recipeParent)
        {
            if (child != recipeUITemplate.transform)
            {
                Destroy(child.gameObject);
            }
        }

        List<RecipeSO> orderList = OrderManager.Instance.GetOrderRecipeSoList();
        foreach (RecipeSO recipeSo in orderList)
        {
            RecipeUI recipeUI = Instantiate(recipeUITemplate, recipeParent);
            recipeUI.UpdateUI(recipeSo);
            recipeUI.gameObject.SetActive(true);
        }
    }
}