using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    private Player player;
    [SerializeField] private float stepSoundRate = 0.3f;
    [SerializeField] private float stepVolume = 0.4f;
    private float stepSoundTimer = 0;
    
    
    private void Start()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        if (player.IsWalking)
        {
            stepSoundTimer += Time.deltaTime;
            if (stepSoundTimer >= stepSoundRate)
            {
                stepSoundTimer = 0;
                SoundManager.Instance.PlayStepSound(stepVolume);
            }
        }
        
    }
}
