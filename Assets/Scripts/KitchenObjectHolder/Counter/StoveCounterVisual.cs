using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounterVisual : MonoBehaviour
{
    [SerializeField] private GameObject stoveOnVisual;
    [SerializeField] private GameObject sizzlingParticle;

    public void ShowStoveEffect()
    {
        stoveOnVisual.SetActive(true);
        sizzlingParticle.SetActive(true);
    }

    public void HideStoveEffect()
    {
        stoveOnVisual.SetActive(false);
        sizzlingParticle.SetActive(false);
    }
}