using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(ConfigurableJoint))]
public class PlayerMovement : MonoBehaviour
{
    public float Throttle { get; private set; } = 0;
    public Vector3 Stabilize { get; private set; } = Vector3.zero;

    [SerializeField] private PlayerSettings settings;

    private PlayerInput input;
    private PlayerStats stats;
    private Rigidbody rigidbody;
    private ConfigurableJoint joint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        stats = GetComponent<PlayerStats>();
        rigidbody = GetComponent<Rigidbody>();
        joint = GetComponent<ConfigurableJoint>();
        stats.LeveledUp += OnLeveledUp;

        OnLeveledUp(PlayerUpgrades.Upgrade.HANDLING);
    }

    void OnDestroy()
    {
        stats.LeveledUp -= OnLeveledUp;
    }

    // Update is called once per frame
    void Update()
    {
        Throttle = Mathf.Clamp01(Throttle + input.Move * Time.deltaTime * settings.throttleRate);
    }

    void FixedUpdate()
    {

        Stabilize = input.IsStabilizing ? Vector3.ClampMagnitude(-rigidbody.linearVelocity, stats.Values[PlayerUpgrades.Upgrade.HANDLING] * settings.stabilizeMultiplier) : Vector3.zero;

        rigidbody.AddRelativeForce(stats.Values[PlayerUpgrades.Upgrade.THROTTLE] * Throttle * Vector3.forward);
        rigidbody.AddForce(Stabilize, ForceMode.VelocityChange);

        Stabilize /= stats.Values[PlayerUpgrades.Upgrade.HANDLING] * settings.stabilizeMultiplier;
    }

    private void OnLeveledUp(PlayerUpgrades.Upgrade upgrade)
    {
        if (upgrade != PlayerUpgrades.Upgrade.HANDLING) return;

        var slerpDrive = joint.slerpDrive;

        slerpDrive.positionSpring = stats.Values[upgrade];
        slerpDrive.positionDamper = 2 * Mathf.Sqrt(slerpDrive.positionSpring * Mathf.Max(rigidbody.inertiaTensor.x, Mathf.Max(rigidbody.inertiaTensor.y, rigidbody.inertiaTensor.z)));
        joint.slerpDrive = slerpDrive;
    }
}
