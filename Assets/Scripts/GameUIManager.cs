using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class GameUIManager : MonoBehaviour
{
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] PlayerStats playerStats;

    private PanelRenderer panelRenderer;
    private TemplateContainer hudElement;
    private TemplateContainer pauseElement;
    private ProgressBar throttleBar;
    private ProgressBar healthBar;
    private ProgressBar progressBar;
    private readonly Dictionary<PlayerUpgrades.Upgrade, ProgressBar> upgradeBars = new();
    private int version = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        panelRenderer = GetComponent<PanelRenderer>();
        GameManager.Instance.Pause += OnPause;

        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    void OnDestroy()
    {
        GameManager.Instance.Pause -= OnPause;
        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    // Update is called once per frame
    void Update()
    {
        throttleBar.value = playerMovement.Throttle;
        healthBar.highValue = playerHealth.MaxHealth;
        healthBar.value = playerHealth.CurrentHealth;
        progressBar.value = GameManager.Instance.Progress;
        throttleBar.title = $"Throttle: {throttleBar.value:P2}";
        healthBar.title = $"Health: {healthBar.value:N2}/{healthBar.highValue:N2}";
        progressBar.title = $"Progress: {progressBar.value:C2}/{progressBar.highValue:C2}";

        foreach (var kvp in upgradeBars)
        {
            kvp.Value.value = playerStats.Levels[kvp.Key];
            kvp.Value.title = $"{kvp.Key.DisplayName()}: {playerStats.Values[kvp.Key]}" + (playerStats.Next[kvp.Key] is { } next ? $" → {next.value} {next.cost:C2}" : "");
        }
    }

    private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
    {
        if (this.version == version) return;

        this.version = version;
        hudElement = rootElement.Q<TemplateContainer>("HUD");
        pauseElement = rootElement.Q<TemplateContainer>("Pause");
        throttleBar = rootElement.Q<ProgressBar>("Throttle");
        healthBar = rootElement.Q<ProgressBar>("Health");
        progressBar = rootElement.Q<ProgressBar>("Progress");
        upgradeBars[PlayerUpgrades.Upgrade.THROTTLE] = rootElement.Q<ProgressBar>("ThrottleUpgrade");
        upgradeBars[PlayerUpgrades.Upgrade.HANDLING] = rootElement.Q<ProgressBar>("HandlingUpgrade");
        upgradeBars[PlayerUpgrades.Upgrade.ATK_RATE] = rootElement.Q<ProgressBar>("AtkRateUpgrade");
        upgradeBars[PlayerUpgrades.Upgrade.HEALTH] = rootElement.Q<ProgressBar>("HealthUpgrade");

        foreach (var kvp in upgradeBars)
        {
            if (kvp.Value.parent is Button button) button.clicked += OnUpgrade(kvp.Key);

            kvp.Value.highValue = playerStats.MaxLevels[kvp.Key];
        }

        progressBar.highValue = GameManager.Instance.Goal;
        rootElement.Q<Button>("Play").clicked += OnPlay;
        rootElement.Q<Button>("Exit").clicked += OnExit;
    }

    private Action OnUpgrade(PlayerUpgrades.Upgrade upgrade)
    {
        return () => playerStats.TryLevelUp(upgrade);
    }

    private void OnPause(bool paused)
    {
        if (paused)
        {
            hudElement.style.display = DisplayStyle.None;
            pauseElement.style.display = DisplayStyle.Flex;
        }
        else
        {
            hudElement.style.display = DisplayStyle.Flex;
            pauseElement.style.display = DisplayStyle.None;
        }
    }

    private static void OnPlay()
    {
        GameManager.Instance.TogglePause();
    }

    private static void OnExit()
    {
        GameManager.Instance.TogglePause();
        SceneManager.LoadScene("Menu");
    }
}
