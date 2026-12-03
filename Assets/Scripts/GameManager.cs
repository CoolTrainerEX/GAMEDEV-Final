using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Collider))]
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

    private Collider collider;
    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        collider = GetComponent<Collider>();
        Pause += OnPause;

        for (int i = 0; i < settings.rockPopulation; i++) SpawnRock();
    }

    void OnDestroy()
    {
        Pause -= OnPause;
    }

    void OnTriggerExit(Collider other)
    {
        other.attachedRigidbody.linearVelocity = Vector3.zero;
        other.attachedRigidbody.AddForce((transform.position - other.attachedRigidbody.position).normalized * settings.boundForce, ForceMode.Impulse);
    }

    private static void OnPause(bool paused)
    {
        Time.timeScale = paused ? 0 : 1;
    }

    public void SpawnRock()
    {
        Instantiate(settings.rock, new Vector3(Random.Range(collider.bounds.min.x, collider.bounds.max.x), Random.Range(collider.bounds.min.y, collider.bounds.max.y), Random.Range(collider.bounds.min.z, collider.bounds.max.z)), Random.rotation);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        Pause.Invoke(isPaused);
    }
}
