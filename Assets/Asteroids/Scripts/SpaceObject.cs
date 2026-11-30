using UnityEngine;

// =====================================================================
// BASE CLASS of everything that flies: Ship, Bullet, Asteroid.
//
// PATTERN: TEMPLATE METHOD
//   Update() is the fixed recipe: 1) OnTick() (changes)  2) move  3) wrap.
//   Children only fill OnTick(). They cannot forget to move or wrap.
// SOLID: O (add a UFO without editing this class) and L (children can replace the parent).
// =====================================================================
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public abstract class SpaceObject : MonoBehaviour
{
    protected Vector2 velocity; // world units per second

    // Public access to the speed, so OTHER components (like ShipMovement) can drive this object
    // without being a child class. This is what keeps ShipMovement separate from Ship.
    public Vector2 Velocity
    {
        get { return velocity; }
        set { velocity = value; }
    }

    protected virtual void Awake()
    {
        // We move objects ourselves, so physics must not move them (Kinematic).
        // Triggers detect touches (OnTrigger...) but do not push.
        var body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.useFullKinematicContacts = true;
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    // THE TEMPLATE METHOD. Private on purpose: children must not replace the recipe.
    void Update()
    {
        OnTick();                                                    // step 1: variable
        transform.position += (Vector3)(velocity * Time.deltaTime);  // step 2: fixed
        ScreenBounds.Wrap(transform);                                // step 3: fixed
    }

    protected virtual void OnTick() { } // the hook: empty by default
}