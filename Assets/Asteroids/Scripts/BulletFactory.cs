using UnityEngine;


// PATTERN: FACTORY METHOD. This is the only place that knows how to obtain a bullet.
// The Ship and the weapons never call Instantiate themselves.




public class BulletFactory : IProjectileSpawner
{
    readonly Bullet prefab; // your Bullet prefab = the prototype

    public BulletFactory(Bullet prefab)
    {
        this.prefab = prefab;
    }

    // The weapons call this to shoot.
    public void Spawn(Vector3 position, Quaternion rotation, Vector2 direction)
    {
        Bullet bullet = Object.Instantiate(prefab, position, rotation); // Unity's Prototype
        bullet.Launch(direction);
    }
}