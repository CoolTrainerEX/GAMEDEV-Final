using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public event Action<PlayerUpgrades.Upgrade> LeveledUp;
    public Dictionary<PlayerUpgrades.Upgrade, int> Levels { get; private set; } = Enum.GetValues(typeof(PlayerUpgrades.Upgrade)).Cast<PlayerUpgrades.Upgrade>().ToDictionary(upgrade => upgrade, _ => 0);
    public Dictionary<PlayerUpgrades.Upgrade, int> MaxLevels => upgrades.upgrades.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Count - 1);
    public Dictionary<PlayerUpgrades.Upgrade, float> Values => upgrades.upgrades.ToDictionary(kvp => kvp.Key, kvp => kvp.Value[Levels[kvp.Key]].value);
    public Dictionary<PlayerUpgrades.Upgrade, PlayerUpgrades.UpgradeData?> Next => upgrades.upgrades.ToDictionary(kvp => kvp.Key, kvp => Levels[kvp.Key] + 1 < kvp.Value.Count ? (PlayerUpgrades.UpgradeData?)kvp.Value[Levels[kvp.Key] + 1] : null);

    [SerializeField] private PlayerUpgrades upgrades;

    public bool TryLevelUp(PlayerUpgrades.Upgrade upgrade)
    {
        if (!(Next[upgrade] is { } next) || float.IsNaN(next.cost) || next.cost > GameManager.Instance.Progress) return false;

        Levels[upgrade]++;
        GameManager.Instance.Progress -= next.cost;

        LeveledUp.Invoke(upgrade);

        return true;
    }
}