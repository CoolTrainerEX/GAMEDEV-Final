using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(AudioSource))]
public class Rock : MonoBehaviour
{
    [SerializeField] private GameSettings settings;

    private Health health;
    private Rigidbody rigidbody;
    private AudioSource audio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<MeshFilter>().mesh = settings.rocks[Random.Range(0, settings.rocks.Count)];
        rigidbody.linearVelocity = Random.insideUnitSphere * settings.rockMaxSpeed;
        rigidbody.angularVelocity = Random.insideUnitSphere * settings.rockMaxSpeed;
        health.Died += OnDied;
    }

    /// Get on awake so <see cref="SetHealth"=> can be called during instantiation.
    void Awake()
    {
        health = GetComponent<Health>();
        rigidbody = GetComponent<Rigidbody>();
        audio = GetComponent<AudioSource>();
    }

    void OnDestroy()
    {
        health.Died -= OnDied;
    }

    public void SetHealth(float value)
    {
        health.MaxHealth = value;
        transform.localScale *= health.MaxHealth;
        rigidbody.mass = health.MaxHealth;
        audio.pitch *= (1 - health.MaxHealth / settings.rockMaxHealth) * 2;
    }

    private void OnDied()
    {
        var explosion = Instantiate(settings.explosion, transform.position, Quaternion.identity);

        GameManager.Instance.Progress += health.MaxHealth * settings.rockLootMultiplier;
        explosion.transform.localScale *= health.MaxHealth;

        GameManager.Instance.SpawnRock();
        Destroy(explosion, explosion.GetComponent<AudioSource>().clip.length);
        Destroy(gameObject);
    }
}
