using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(AudioSource))]
public class Rock : MonoBehaviour
{
    [SerializeField] private GameSettings settings;

    private Health health;
    private AudioSource audio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var rigidbody = GetComponent<Rigidbody>();

        health = GetComponent<Health>();
        audio = GetComponent<AudioSource>();
        GetComponent<MeshFilter>().mesh = settings.rocks[Random.Range(0, settings.rocks.Count)];
        health.MaxHealth = Random.Range(settings.rockMinHealth, settings.rockMaxHealth);
        transform.localScale *= health.MaxHealth;
        rigidbody.mass = health.MaxHealth;
        rigidbody.linearVelocity = Random.insideUnitSphere * settings.rockMaxSpeed;
        rigidbody.angularVelocity = Random.insideUnitSphere * settings.rockMaxSpeed;
        audio.pitch *= (1 - health.MaxHealth / settings.rockMaxHealth) * 2;
        health.Died += OnDied;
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
