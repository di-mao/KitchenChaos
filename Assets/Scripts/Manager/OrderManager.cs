using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance { get; private set; }
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeSucceed;
    public event EventHandler OnRecipeFailed;

    [SerializeField] private RecipeSOListSO recipeSoListSo; // 全食谱数据列表
    [SerializeField] private float orderRate = 2f; // 下单频率
    private bool isStartOrder = false; // 是否开始下单
    [SerializeField] private int maxOrderCount = 5; // 最大订单数
    [SerializeField] private int orderCount = 0; // 当前订单数
    private List<RecipeSO> orderRecipeSoList = new(); // 订单上的食谱数据列表
    private float orderTimer = 0; // 订单生成计时器
    private int successDeliveryCount; // 成功交付数

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameManager.Instance.OnStateChange += GameManager_OnStateChange;
    }

    private void GameManager_OnStateChange(object sender, EventArgs e)
    {
        if (GameManager.Instance.IsPlayingState())
        {
            StartSpawnOrder();
        }
    }

    private void Update()
    {
        // 营业中 且 订单数没有超额
        if (isStartOrder && orderCount < maxOrderCount)
        {
            OrderUpdate();
        }
    }

    // 计时创建订单
    private void OrderUpdate()
    {
        orderTimer += Time.deltaTime;
        if (orderTimer >= orderRate)
        {
            orderTimer = 0;
            OrderANewRecipe();
        }
    }

    // 创建新的订单
    private void OrderANewRecipe()
    {
        int index = Random.Range(0, recipeSoListSo.recipeSoList.Count);
        orderRecipeSoList.Add(recipeSoListSo.recipeSoList[index]);
        orderCount++;
        OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
    }

    // 递菜
    public void DeliveryRecipe(PlateKitchenObject plate)
    {
        RecipeSO correctRecipe = null;
        // 遍历订单里的菜谱
        foreach (RecipeSO recipeSo in orderRecipeSoList)
        {
            if (IsCorrect(recipeSo, plate))
            {
                correctRecipe = recipeSo;
                break;
            }
        }

        if (correctRecipe == null)
        {
            Debug.Log("上菜失败");
            OnRecipeFailed?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            orderRecipeSoList.Remove(correctRecipe);
            OnRecipeSucceed?.Invoke(this, EventArgs.Empty);
            successDeliveryCount++;
            Debug.Log("上菜成功！");
        }
    }

    // 比对递上来的菜与订单列表里的菜谱是否匹配
    public bool IsCorrect(RecipeSO recipeSo, PlateKitchenObject plate)
    {
        List<KitchenObjectSO> list1 = recipeSo.kitchenObjectSoList;
        List<KitchenObjectSO> list2 = plate.GetKitchenObjectSoList();

        if (list1.Count != list2.Count) return false;

        foreach (KitchenObjectSO kitchenObjectSo in list1)
        {
            if (!list2.Contains(kitchenObjectSo))
            {
                return false;
            }
        }

        return true;
    }

    public List<RecipeSO> GetOrderRecipeSoList()
    {
        return orderRecipeSoList;
    }

    public void StartSpawnOrder()
    {
        isStartOrder = true;
    }

    /// <summary>
    /// 获取成功交付订单数
    /// </summary>
    /// <returns>交付订单数</returns>
    public int GetSuccessDeliveryCount()
    {
        return successDeliveryCount;
    }
}