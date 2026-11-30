using UnityEngine;

// The ship now has ONE job (SOLID S): its life.
// invincibility, blinking, dying and respawning. Movement is in ShipMovement,
// shooting is in WeaponController.
public class Ship : SpaceObject
{
    [SerializeField] float invincibleTime = 2f; // seconds of protection after respawn

    SpriteRenderer sprite;
    float invincibleUntil;

    // Announces "I died". GameManager listens (Observer idea).
    public event System.Action Destroyed;

    public bool IsInvincible => Time.time < invincibleUntil;

    protected override void Awake()
    {
        base.Awake(); // keep the physics setup of SpaceObject
        sprite = GetComponent<SpriteRenderer>();
    }

    // The Template Method hook: here, only the blinking.
    protected override void OnTick()
    {
        if (Time.timeScale == 0f) return;
        sprite.enabled = !IsInvincible || Mathf.FloorToInt(Time.time * 10f) % 2 == 0;
    }

    public void Respawn()
    {
        gameObject.SetActive(true); // first: this also re-enables the other ship components
        transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        velocity = Vector2.zero;
        invincibleUntil = Time.time + invincibleTime;
        sprite.enabled = true;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (IsInvincible || !gameObject.activeSelf) return;
        if (other.GetComponent<Asteroid>() == null) return; // only asteroids can kill us
        Die();
    }

    void Die()
    {
        gameObject.SetActive(false);
        Destroyed?.Invoke();
    }
}