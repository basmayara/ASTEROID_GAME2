using UnityEngine;

// A bullet. Movement and screen wrapping come from SpaceObject (Template Method).
//
// PROTOTYPE: we do NOT write the pattern by hand. In Unity it already exists:
// the Bullet PREFAB is the prototype, and Instantiate(prefab) makes a copy of it.
// (See BulletFactory.cs, where Instantiate is called.)
public class Bullet : SpaceObject
{
    [SerializeField] float speed = 12f;
    [SerializeField] float lifetime = 1.2f; // seconds before the bullet disappears alone

    bool used; // protects against hitting two asteroids in the same frame

    // Called by BulletFactory right after the bullet is created.
    public void Launch(Vector2 direction)
    {
        velocity = direction.normalized * speed; // normalized = length 1, so the speed is always the same
        Destroy(gameObject, lifetime);           // delete the bullet after "lifetime" seconds
    }

    // Unity calls this once when this trigger starts touching another collider.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        Asteroid asteroid = other.GetComponent<Asteroid>();
        if (asteroid == null) return; // we touched something that is not an asteroid

        used = true;
        asteroid.Hit();
        Destroy(gameObject);
    }
}