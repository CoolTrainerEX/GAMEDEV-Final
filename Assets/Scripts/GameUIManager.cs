using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class GameUIManager : MonoBehaviour
{
    private PanelRenderer panelRenderer;
    private TemplateContainer hudElement;
    private TemplateContainer pauseElement;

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

    private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
    {
        if (this.version == version) return;

        this.version = version;
        hudElement = rootElement.Q<TemplateContainer>("HUD");
        pauseElement = rootElement.Q<TemplateContainer>("Pause");
        rootElement.Q<Button>("Play").clicked += OnPlay;
        rootElement.Q<Button>("Exit").clicked += OnExit;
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
