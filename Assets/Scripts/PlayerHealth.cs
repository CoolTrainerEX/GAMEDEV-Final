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
        stats.HealthLvlChange += OnHealthLvlChange;

        OnHealthLvlChange();
        base.Start();
    }

    void OnDestroy()
    {
        Died -= OnDied;
        stats.HealthLvlChange -= OnHealthLvlChange;
    }

    private static void OnDied()
    {
        SceneManager.LoadScene("Lose");
    }

    private void OnHealthLvlChange()
    {
        MaxHealth = stats.GetValue(PlayerUpgrades.Upgrade.HEALTH);
    }
}
