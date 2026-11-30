using UnityEngine;

// =====================================================================
// PATTERN: DECORATOR
//
// Problem: we want to ADD new abilities to a weapon (faster fire, shooting backwards...)
// without editing the weapon class, and we want to COMBINE them. Making a class for every
// combination (RapidTripleBackShot...) would explode.
//
// Solution: a decorator IS an IWeapon and HAS an IWeapon inside ("inner"). It calls the inner
// weapon and adds something. Decorators can wrap each other like Russian dolls:
//     new BackShotDecorator( new RapidFireDecorator( new Weapon(stats) ) )
// The new ability lives only in that object. The original weapon class is not touched.
// =====================================================================
public abstract class WeaponDecorator : IWeapon
{
    protected readonly IWeapon inner; // the wrapped weapon

    protected WeaponDecorator(IWeapon inner)
    {
        this.inner = inner;
    }

    // By default a decorator just forwards everything to the inner weapon.
    // Children override only what they want to change.
    public virtual string Name => inner.Name;
    public virtual float Cooldown => inner.Cooldown;
    public virtual Color Tint => inner.Tint;

    public virtual void Fire(IProjectileSpawner spawner, Vector3 position, Quaternion rotation)
    {
        inner.Fire(spawner, position, rotation);
    }
}

// Option 1: shoots twice as fast. Changes only the cooldown and the color.
public class RapidFireDecorator : WeaponDecorator
{
    const float CooldownFactor = 0.5f;

    public RapidFireDecorator(IWeapon inner) : base(inner) { }

    public override string Name => inner.Name + " + rapid fire";
    public override float Cooldown => inner.Cooldown * CooldownFactor;
    public override Color Tint => Color.Lerp(inner.Tint, Color.yellow, 0.5f); // a bit yellow
}

// Option 2: also shoots one bullet backwards. Changes only Fire.
public class BackShotDecorator : WeaponDecorator
{
    public BackShotDecorator(IWeapon inner) : base(inner) { }

    public override string Name => inner.Name + " + back shot";

    public override void Fire(IProjectileSpawner spawner, Vector3 position, Quaternion rotation)
    {
        inner.Fire(spawner, position, rotation); // 1) the normal shot (the inner weapon)

        // 2) the new functionality: one more bullet, turned by 180 degrees.
        Quaternion back = rotation * Quaternion.Euler(0f, 0f, 180f);
        Vector3 spawnPoint = position + back * Vector3.up * Weapon.MuzzleDistance;
        spawner.Spawn(spawnPoint, back, back * Vector3.up);
    }
}

// The list of upgrades, in order. WeaponManager applies them one on top of the other.
// SOLID O: a new upgrade = a new decorator class + one line here.
public static class WeaponUpgrades
{
    public static readonly System.Func<IWeapon, IWeapon>[] Default =
    {
        weapon => new RapidFireDecorator(weapon),
        weapon => new BackShotDecorator(weapon)
    };
}