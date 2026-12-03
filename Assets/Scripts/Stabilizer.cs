using UnityEngine;

public class Stabilizer : Thruster
{
    private PlayerMovement movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        movement = GetComponentInParent<PlayerMovement>();

        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (movement.Stabilize != Vector3.zero) transform.forward = -movement.Stabilize;

        strength = Mathf.Log(movement.Stabilize.magnitude + 1);

        base.Update();
    }
}
