using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float Throttle { get; private set; } = 0;
    public Vector3 Stabilize { get; private set; } = Vector3.zero;

    [SerializeField] private PlayerSettings settings;

    private PlayerInput input;
    private PlayerStats stats;
    private Rigidbody rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        stats = GetComponent<PlayerStats>();
        rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Throttle = Mathf.Clamp01(Throttle + input.Move * Time.deltaTime * settings.throttleRate);
    }

    void FixedUpdate()
    {
        rigidbody.AddRelativeForce(stats.GetValue(PlayerUpgrades.Upgrade.MAX_THROTTLE) * Throttle * Vector3.forward);
        rigidbody.MoveRotation(Quaternion.Slerp(rigidbody.rotation, Camera.main.transform.rotation, stats.GetValue(PlayerUpgrades.Upgrade.HANDLING) * Time.fixedDeltaTime));

        Stabilize = input.IsStabilizing ? Vector3.ClampMagnitude(-rigidbody.linearVelocity, stats.GetValue(PlayerUpgrades.Upgrade.HANDLING) * settings.stabilizeMultiplier) : Vector3.zero;

        rigidbody.AddForce(Stabilize);

        Stabilize /= stats.GetValue(PlayerUpgrades.Upgrade.HANDLING) * settings.stabilizeMultiplier;
    }
}
