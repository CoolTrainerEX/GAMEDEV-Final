using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerAtk : MonoBehaviour
{
    [SerializeField] private PlayerSettings settings;
    [SerializeField] private Transform spawn;

    private PlayerStats stats;
    private PlayerInput input;
    private Rigidbody rigidbody;
    private float time = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stats = GetComponent<PlayerStats>();
        input = GetComponent<PlayerInput>();
        rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (time <= 1 / stats.GetValue(PlayerUpgrades.Upgrade.ATK_RATE))
        {
            time += Time.deltaTime;
            return;
        }

        if (!input.IsAttacking) return;

        var laser = Instantiate(settings.laser, spawn.position, spawn.rotation);

        laser.GetComponent<Rigidbody>().linearVelocity = rigidbody.linearVelocity;
        time = 0;
    }
}
