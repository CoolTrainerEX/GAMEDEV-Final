using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public event Action HealthLvlChange;
    public int HealthLvl
    {
        get => healthLvl;
        set
        {
            healthLvl = value;
            HealthLvlChange.Invoke();
        }
    }

    public float MaxThrottle => upgrades.maxThrottle[maxThrottleLvl];
    public float Handling => upgrades.handling[handlingLvl];
    public float AtkRate => upgrades.atkRate[atkRateLvl];
    public float Health => upgrades.health[healthLvl];

    [SerializeField] private PlayerUpgrades upgrades;
    [SerializeField] private int maxThrottleLvl = 0;
    [SerializeField] private int handlingLvl = 0;
    [SerializeField] private int atkRateLvl = 0;
    [SerializeField] private int healthLvl = 0;
}