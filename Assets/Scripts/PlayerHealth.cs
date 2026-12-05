using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerStats))]
public class PlayerHealth : Health
{
    private PlayerStats stats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        stats = GetComponent<PlayerStats>();
        Died += OnDied;
        stats.LeveledUp += OnLeveledUp;

        OnLeveledUp(PlayerUpgrades.Upgrade.HEALTH);
        base.Start();
    }

    void OnDestroy()
    {
        Died -= OnDied;
        stats.LeveledUp -= OnLeveledUp;
    }

    private static void OnDied()
    {
        SceneManager.LoadScene("Lose");
    }

    private void OnLeveledUp(PlayerUpgrades.Upgrade upgrade)
    {
        if (upgrade != PlayerUpgrades.Upgrade.HEALTH) return;

        MaxHealth = stats.Values[upgrade];
    }
}
