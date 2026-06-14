using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCompleteVisual : MonoBehaviour
{
    [Serializable]
    public class KitchenObjectSo_Model
    {
        public KitchenObjectSO kitchenObjectSo;
        public GameObject model;
    }

    [SerializeField] private List<KitchenObjectSo_Model> modelMap;
    
    public void ShowKitchenObjectModel(KitchenObjectSO kitchenObjectSo)
    {
        foreach (KitchenObjectSo_Model item in modelMap)
        {
            if (item.kitchenObjectSo == kitchenObjectSo)
            {
                item.model.SetActive(true);
                return;
            }
        }
    }
}
