using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private Transform kitchenObjectList;
    [SerializeField] private Image iconUITemplate;

    private void Start()
    {
        iconUITemplate.gameObject.SetActive(false);
    }

    public void UpdateUI(RecipeSO recipeSo)
    {
        recipeNameText.text = recipeSo.recipeName;
        foreach (KitchenObjectSO kitchenObjectSo in recipeSo.kitchenObjectSoList)
        {
            Image newIconUI = Instantiate(iconUITemplate, kitchenObjectList);
            newIconUI.sprite = kitchenObjectSo.sprite;
            newIconUI.gameObject.SetActive(true);
        }
    }
}
