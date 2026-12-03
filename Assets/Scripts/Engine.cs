public class Engine : Thruster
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
        strength = movement.Throttle;

        base.Update();
    }
}
