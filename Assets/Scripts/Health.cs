using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Health : MonoBehaviour
{
    public event Action Died;
    public float MaxHealth { get => maxHealth; set => maxHealth = health = value; }
    public float CurrentHealth
    {
        get => health;
        set
        {
            health = value;

            if (health > 0) audio.PlayOneShot(damageAudio);
            else Died.Invoke();
        }
    }

    [SerializeField] private GameSettings settings;
    [SerializeField] private float maxHealth;
    [SerializeField] private float health;
    [SerializeField] private AudioClip damageAudio;

    private AudioSource audio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Wall")) return;

        CurrentHealth -= collision.impulse.magnitude * settings.collisionDamageMultiplier;
    }
}
