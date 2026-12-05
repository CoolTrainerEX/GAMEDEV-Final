using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public event Action<PlayerUpgrades.Upgrade> LeveledUp;
    public Dictionary<PlayerUpgrades.Upgrade, int> Levels { get; private set; } = Enum.GetValues(typeof(PlayerUpgrades.Upgrade)).Cast<PlayerUpgrades.Upgrade>().ToDictionary(upgrade => upgrade, _ => 0);
    public Dictionary<PlayerUpgrades.Upgrade, float> Values => upgrades.upgrades.ToDictionary(kvp => kvp.Key, kvp => kvp.Value[Levels[kvp.Key]].value);
    public Dictionary<PlayerUpgrades.Upgrade, float> Costs => upgrades.upgrades.ToDictionary(kvp => kvp.Key, kvp => Levels[kvp.Key] + 1 < kvp.Value.Count ? kvp.Value[Levels[kvp.Key] + 1].cost : float.NaN);

    [SerializeField] private PlayerUpgrades upgrades;

    public bool TryLevelUp(PlayerUpgrades.Upgrade upgrade)
    {
        if (float.IsNaN(Costs[upgrade]) || Costs[upgrade] > GameManager.Instance.Progress) return false;

        Levels[upgrade]++;
        GameManager.Instance.Progress -= Costs[upgrade];

        LeveledUp.Invoke(upgrade);

        return true;
    }
}