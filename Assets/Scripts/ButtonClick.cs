using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
[RequireComponent(typeof(AudioSource))]
public class ButtonClick : MonoBehaviour
{
    [SerializeField] private UISettings settings;

    private PanelRenderer panelRenderer;
    private AudioSource audio;
    private int version = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panelRenderer = GetComponent<PanelRenderer>();
        audio = GetComponent<AudioSource>();

        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }
    void OnDestroy()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
    {
        if (this.version == version) return;

        this.version = version;

        foreach (var button in rootElement.Query<Button>().Build())
        {
            button.clicked += OnClick;
        }
    }

    private void OnClick()
    {
        audio.PlayOneShot(settings.clickAudio);
    }
}
