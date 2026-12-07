using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

[RequireComponent(typeof(PanelRenderer))]
public class MenuManager : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;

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
        rootElement.Q<Button>("Play").clicked += () => SceneManager.LoadScene("Game");
        rootElement.Q<Button>("Settings").clicked += () => rootElement.Q<VisualElement>("SettingsModal").style.display = DisplayStyle.Flex;
        rootElement.Q<Button>("Exit").clicked += () => rootElement.Q<VisualElement>("ExitModal").style.display = DisplayStyle.Flex;
        rootElement.Q<Button>("ExitBtn").clicked += () => Application.Quit();

        rootElement.Q<Slider>("MusicVol").RegisterValueChangedCallback(evt => mixer.SetFloat("MusicVol", Mathf.Log10(Mathf.Max(evt.newValue, 0.0001f)) * 20));

        foreach (var btn in rootElement.Query<Button>(className: "modal-exit").Build()) btn.clicked += () => btn.parent.parent.style.display = DisplayStyle.None;
    }
}
