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
        Vector3 position;
        SphereCollider collider;
        var health = Random.Range(settings.rockMinHealth, settings.rockMaxHealth);

        do
        {
            position = new Vector3(Random.Range(settings.bounds.min.x, settings.bounds.max.x), Random.Range(settings.bounds.min.y, settings.bounds.max.y), Random.Range(settings.bounds.min.z, settings.bounds.max.z));
            collider = settings.rock.GetComponent<SphereCollider>();
        } while (Physics.CheckSphere(position + collider.center, collider.radius * settings.rock.transform.localScale.x * health));

        Instantiate(settings.rock, position, Random.rotation).GetComponent<Rock>().SetHealth(health);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        Pause.Invoke(isPaused);
    }
}
