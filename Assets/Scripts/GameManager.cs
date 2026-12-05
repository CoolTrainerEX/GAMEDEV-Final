using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public event Action<bool> Pause;
    public float Goal => settings.goal;
    public float Progress
    {
        get => progress; set
        {
            progress = value;

            if (progress >= Goal) SceneManager.LoadScene("Win");
        }
    }

    [SerializeField] private GameSettings settings;
    [SerializeField] private float progress;

    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        Pause += OnPause;

        for (int i = 0; i < settings.rockPopulation; i++) SpawnRock();
    }

    void OnDestroy()
    {
        Pause -= OnPause;
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(settings.bounds.center, settings.bounds.size);
    }

    private static void OnPause(bool paused)
    {
        Time.timeScale = paused ? 0 : 1;
    }

    public void SpawnRock()
    {
        Instantiate(settings.rock, new Vector3(Random.Range(settings.bounds.min.x, settings.bounds.max.x), Random.Range(settings.bounds.min.y, settings.bounds.max.y), Random.Range(settings.bounds.min.z, settings.bounds.max.z)), Random.rotation);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        Pause.Invoke(isPaused);
    }
}
