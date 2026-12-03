using System;
using System.Collections.Generic;
using UnityEngine;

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
        MAX_THROTTLE, HANDLING, ATK_RATE, HEALTH
    }

    [SerializeField] public Dictionary<Upgrade, List<UpgradeData>> upgrades;
}
