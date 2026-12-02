using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Laser : MonoBehaviour
{
    [SerializeField] private PlayerSettings settings;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Rigidbody>().linearVelocity += transform.forward * settings.laserSpeed;
        Destroy(gameObject, settings.laserLifetime);
    }

    void OnTriggerEnter(Collider other)
    {

        if (!other.TryGetComponent<Health>(out var health)) return;

        health.CurrentHealth -= settings.atkDamage;
        Destroy(gameObject);
    }
}
