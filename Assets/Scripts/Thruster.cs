using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
[RequireComponent(typeof(AudioSource))]
public class Thruster : MonoBehaviour
{
    protected float strength;

    private ParticleSystem.MainModule main;
    private ParticleSystem.EmissionModule emission;
    private AudioSource audio;
    private float startSpeed;
    private float rateOverTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        var particle = GetComponent<ParticleSystem>();

        main = particle.main;
        emission = particle.emission;
        audio = GetComponent<AudioSource>();
        startSpeed = main.startSpeed.constant;
        rateOverTime = emission.rateOverTime.constant;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        main.startSpeed = strength * startSpeed;
        emission.rateOverTime = strength * rateOverTime;
        audio.volume = strength;
    }
}
