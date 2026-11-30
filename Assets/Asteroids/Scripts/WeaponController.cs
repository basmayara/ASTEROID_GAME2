using UnityEngine;

// =====================================================================
// Shooting component. It is SEPARATE from the Ship (SOLID S).
//
// LOOSE COUPLING: it does not know the Ship class, and the Ship does not know it.
// They only share the same GameObject (position and rotation) and the IInputProvider contract.
// If you do not want a weapon, just remove this component: the ship still flies.
// =====================================================================
public class WeaponController : MonoBehaviour
{
    [SerializeField] Bullet bulletPrefab;        // drag the Bullet prefab here (Unity's Prototype)
    [SerializeField] MonoBehaviour inputSource;  // drag the "Input" object here

    IInputProvider input;
    IProjectileSpawner spawner;
    WeaponManager weapons;
    SpriteRenderer sprite;   // optional: used only to tint the ship
    float nextFireTime;

    void Awake()
    {
        input = (IInputProvider)inputSource;
        spawner = new BulletFactory(bulletPrefab);
        weapons = new WeaponManager(WeaponStats.Defaults, WeaponUpgrades.Default);
        weapons.Changed += OnWeaponChanged;
        sprite = GetComponent<SpriteRenderer>();
    }

    // Unity calls OnEnable every time the object is activated. The ship is hidden when it dies
    // and shown again when it respawns, so it always restarts with the basic weapon.
    // The Ship does not need to tell us anything.
    void OnEnable()
    {
        weapons.Reset();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // paused

        if (input.SwitchWeaponPressed) weapons.NextWeapon();    // STRATEGY: swap the weapon
        if (input.UpgradePressed) weapons.NextUpgrade();        // DECORATOR: add or remove abilities

        if (input.Fire && Time.time >= nextFireTime)
        {
            IWeapon weapon = weapons.Current;
            nextFireTime = Time.time + weapon.Cooldown;
            weapon.Fire(spawner, transform.position, transform.rotation);
        }
    }

    void OnWeaponChanged(IWeapon weapon)
    {
        if (sprite != null) sprite.color = weapon.Tint;
    }
}