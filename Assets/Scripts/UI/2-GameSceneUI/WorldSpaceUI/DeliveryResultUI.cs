using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryResultUI : MonoBehaviour
{
    private const string IS_SHOW = "IsShow";
    [SerializeField] private Animator deliveryUISuccessAnimator;
    [SerializeField] private Animator deliveryUIFailAnimator;

    private void Start()
    {
        OrderManager.Instance.OnRecipeSucceed += OrderManager_OnRecipeSucceed;
        OrderManager.Instance.OnRecipeFailed += OrderManager_OnRecipeFailed;
    }

    private void OrderManager_OnRecipeFailed(object sender, EventArgs e)
    {
        deliveryUIFailAnimator.gameObject.SetActive(true);
        deliveryUIFailAnimator.SetTrigger(IS_SHOW);
    }

    private void OrderManager_OnRecipeSucceed(object sender, EventArgs e)
    {
        deliveryUISuccessAnimator.gameObject.SetActive(true);
        deliveryUISuccessAnimator.SetTrigger(IS_SHOW);
    }
}