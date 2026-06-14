using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenObjectGridUI : MonoBehaviour
{
    [SerializeField] private KitchenObjectIconUI kitchenObjectIconUI;

    private void Start()
    {
        kitchenObjectIconUI.Hide();
    }

    public void ShowKitchenObjectUI(KitchenObjectSO kitchenObjectSo)
    {
        KitchenObjectIconUI newKitchenObjectIconUI = Instantiate(kitchenObjectIconUI, transform);
        newKitchenObjectIconUI.Show(kitchenObjectSo.sprite);
    }
}
