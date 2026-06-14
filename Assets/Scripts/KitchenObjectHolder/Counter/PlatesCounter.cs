using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatesCounter : BaseCounter
{
    [Header("自己的属性")]
    [SerializeField] private KitchenObjectSO plateSo;

    [SerializeField] private float spawnRate = 3;
    [SerializeField] private int plateCountMax = 5;
    private List<KitchenObject> platesList = new List<KitchenObject>();
    private float timer = 0;

    private void Update()
    {
        if (platesList.Count < plateCountMax)
        {
            timer += Time.deltaTime;
            if (timer >= spawnRate)
            {
                SpawnPlate();
                timer = 0;
            }
        }
    }

    public override void Interact(Player player)
    {
        //玩家手上没食材
        if (!player.IsHaveKitchenObject())
        {
            //当前柜台有盘子
            if (platesList.Count > 0)
            {
                // 柜台盘子 -> 玩家
                player.AddKitchenObject(platesList[^1]);
                platesList.RemoveAt(platesList.Count - 1);
            }
        }
    }

    public void SpawnPlate()
    {
        KitchenObject plate = Instantiate(plateSo.prefab, GetHolderPoint().transform).GetComponent<KitchenObject>();
        plate.transform.localPosition = Vector3.zero + Vector3.up * (0.1f * platesList.Count);
        platesList.Add(plate);
    }
}