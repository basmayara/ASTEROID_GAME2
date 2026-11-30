using UnityEngine;



[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public abstract class SpaceObject : MonoBehaviour
{
    protected Vector2 velocity; // world units per second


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