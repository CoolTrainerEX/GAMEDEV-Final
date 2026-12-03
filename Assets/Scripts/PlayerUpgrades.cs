using System;
using System.Collections.Generic;
using UnityEngine;

public static class UpgradeExtensions
{
    public static string DisplayName(this PlayerUpgrades.Upgrade upgrade)
    {
        return upgrade switch
        {
            PlayerUpgrades.Upgrade.MAX_THROTTLE => "Max Throttle",
            PlayerUpgrades.Upgrade.HANDLING => "Handling",
            PlayerUpgrades.Upgrade.ATK_RATE => "Attack Rate",
            PlayerUpgrades.Upgrade.HEALTH => "Health",
            _ => "",
        };
    }
}

[CreateAssetMenu(fileName = "PlayerUpgrades", menuName = "Scriptable Objects/PlayerUpgrades")]
public class PlayerUpgrades : ScriptableObject
{
    [Serializable]
    public struct UpgradeData
    {
        public float cost;
        public float value;
    }

    public enum Upgrade
    {
        MAX_THROTTLE,
        HANDLING,
        ATK_RATE,
        HEALTH
    }

    [SerializeField] public Dictionary<Upgrade, List<UpgradeData>> upgrades;
}
