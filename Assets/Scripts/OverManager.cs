using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

[RequireComponent(typeof(PanelRenderer))]
public class OverManager : MonoBehaviour
{
    private PanelRenderer panelRenderer;
    private int version = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panelRenderer = GetComponent<PanelRenderer>();

        panelRenderer.RegisterUIReloadCallback(OnUIReload);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    void OnDestroy()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
    {
        if (this.version == version) return;

        this.version = version;
        rootElement.Q<Button>("Play").clicked += OnPlay;
        rootElement.Q<Button>("Exit").clicked += OnExit;
    }

    private static void OnPlay()
    {
        SceneManager.LoadScene("Game");
    }

    private static void OnExit()
    {
        SceneManager.LoadScene("Menu");
    }
}
