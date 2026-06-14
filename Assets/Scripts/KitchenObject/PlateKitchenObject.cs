using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObject
{
    [SerializeField] private List<KitchenObjectSO> validKitchenObjectSoList;
    [SerializeField] private PlateCompleteVisual plateCompleteVisual;
    [SerializeField] private KitchenObjectGridUI kitchenObjectGridUI;
    private List<KitchenObjectSO> kitchenObjectSoList = new List<KitchenObjectSO>();
    
    public bool AddKitchenObjectSo(KitchenObjectSO kitchenObjectSo)
    {
        if (kitchenObjectSoList.Contains(kitchenObjectSo))
        {
            Debug.Log("已包含 " + kitchenObjectSo.name);
            return false;
        }
        if (!validKitchenObjectSoList.Contains(kitchenObjectSo))
        {
            Debug.Log(kitchenObjectSo.name + "不能装盘");
            return false;
        }
        plateCompleteVisual.ShowKitchenObjectModel(kitchenObjectSo);
        kitchenObjectGridUI.ShowKitchenObjectUI(kitchenObjectSo);
        kitchenObjectSoList.Add(kitchenObjectSo);
        return true;
    }

    public List<KitchenObjectSO> GetKitchenObjectSoList()
    {
        return kitchenObjectSoList;
    }
    
}
