using UnityEngine;

// =====================================================================
// ONE class for ALL basic weapons: it is COMPOSED of a WeaponStats (its characteristics).
// Single shot and triple shot are the same class with different numbers.
// Each time it fires, it asks the spawner to create (instantiate) its bullets.
// =====================================================================
public class Weapon : IWeapon
{
    public const float MuzzleDistance = 0.5f; // bullets start a bit in front of the ship

    readonly WeaponStats stats; // composition: the weapon HAS stats

    public Weapon(WeaponStats stats)
    {
        this.stats = stats;
    }

    public string Name => stats.Name;
    public float Cooldown => stats.Cooldown;
    public Color Tint => stats.Tint;

    public void Fire(IProjectileSpawner spawner, Vector3 position, Quaternion rotation)
    {
        // "rotation * Vector3.up" = the direction the ship is pointing to.
        Vector3 spawnPoint = position + rotation * Vector3.up * MuzzleDistance;

        int count = stats.BulletCount;
        for (int i = 0; i < count; i++)
        {
            // Spread the bullets around the center. Examples:
            // 1 bullet -> 0 degrees. 3 bullets with 12 degrees -> -12, 0, +12.
            float offset = count == 1 ? 0f : (i - (count - 1) / 2f) * stats.SpreadAngle;

            Quaternion shotRotation = rotation * Quaternion.Euler(0f, 0f, offset);
            spawner.Spawn(spawnPoint, shotRotation, shotRotation * Vector3.up);
        }
    }
}