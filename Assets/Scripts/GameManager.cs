using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public event Action<bool> Pause;
    public float Progress
    {
        get => progress; set
        {
            progress = value;

            if (progress >= settings.goal) SceneManager.LoadScene("Win");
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
    }

    void OnDestroy()
    {
        Pause -= OnPause;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Rock")) Destroy(other.gameObject);
        else if (other.CompareTag("Player")) Debug.Log("Out of bounds.");
    }

    private static void OnPause(bool paused)
    {
        Time.timeScale = paused ? 0 : 1;
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        Pause.Invoke(isPaused);
    }

}
