using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public event Action<bool> Pause;

    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        Pause += OnPause;
    }

    void OnDestroy()
    {
        Instance = null;
        Pause -= OnPause;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnPause(bool paused)
    {
        Time.timeScale = paused ? 0 : 1;
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        Pause.Invoke(isPaused);
    }

}
