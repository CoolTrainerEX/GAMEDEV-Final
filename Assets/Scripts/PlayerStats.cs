using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public event Action HealthLvlChange;

    [SerializeField] private PlayerUpgrades upgrades;
    [SerializeField] private Dictionary<PlayerUpgrades.Upgrade, int> upgradeLvls = Enum.GetValues(typeof(PlayerUpgrades.Upgrade)).Cast<PlayerUpgrades.Upgrade>().ToDictionary(upgrade => upgrade, _ => 0);

    public float GetValue(PlayerUpgrades.Upgrade upgrade)
    {
        return upgrades.upgrades[upgrade][upgradeLvls[upgrade]].value;
    }

    public bool LvlUp(PlayerUpgrades.Upgrade upgrade)
    {
        if (upgradeLvls[upgrade] >= upgrades.upgrades[upgrade].Count) return false;

        var cost = upgrades.upgrades[upgrade][upgradeLvls[upgrade] + 1].cost;

        if (cost > GameManager.Instance.Progress) return false;

        upgradeLvls[upgrade]++;
        GameManager.Instance.Progress -= cost;

        if (upgrade == PlayerUpgrades.Upgrade.HEALTH) HealthLvlChange.Invoke();

        return true;
    }
}