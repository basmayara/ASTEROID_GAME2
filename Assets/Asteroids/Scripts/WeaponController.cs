using UnityEngine;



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