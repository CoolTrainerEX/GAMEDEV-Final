using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerAtk : MonoBehaviour
{
    [SerializeField] private PlayerSettings settings;
    [SerializeField] private Transform spawn;

    private PlayerInput input;
    private Rigidbody rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!input.IsAttacking) return;

        var laser = Instantiate(settings.laser, spawn.position, spawn.rotation);

        laser.GetComponent<Rigidbody>().linearVelocity = rigidbody.linearVelocity;
    }
}
