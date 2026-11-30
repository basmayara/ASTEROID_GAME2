using UnityEngine;

// =====================================================================
// Movement component of the ship (SOLID S): it only turns, thrusts and slows down.
// It changes the speed of the Ship through the public Velocity property.
// =====================================================================
[RequireComponent(typeof(Ship))]
public class ShipMovement : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 140f; // degrees per second
    [SerializeField] float thrustPower = 4f;     // acceleration when pushing forward
    [SerializeField] float maxSpeed = 4f;        // speed limit
    [SerializeField] float damping = 1f;         // natural slow down

    [SerializeField] MonoBehaviour inputSource;  // drag the "Input" object here

    IInputProvider input;
    Ship ship;

    void Awake()
    {
        input = (IInputProvider)inputSource;
        ship = GetComponent<Ship>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // paused

        float dt = Time.deltaTime;

        // 1) Rotate (minus sign: a positive input must turn clockwise).
        transform.Rotate(0f, 0f, -input.Rotation * rotationSpeed * dt);

        // 2) Thrust: add speed in the direction the tip points to.
        Vector2 velocity = ship.Velocity;
        if (input.Thrust)
            velocity += (Vector2)transform.up * thrustPower * dt;

        // 3) Friction, then speed limit.
        velocity *= Mathf.Max(0f, 1f - damping * dt);
        ship.Velocity = Vector2.ClampMagnitude(velocity, maxSpeed);
    }
}