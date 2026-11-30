using UnityEngine;

// What a weapon needs in order to shoot: "something that can spawn a bullet".
// The weapon does not know HOW bullets are created (prefab? Instantiate?): LOOSE COUPLING.
public interface IProjectileSpawner
{
    void Spawn(Vector3 position, Quaternion rotation, Vector2 direction);
}


// INTERFACE of every weapon. SOLID O: to add a weapon or a decorator, we write a new
// class that implements it. Nothing else is edited.
// A weapon does NOT know the Ship: it receives a position and a rotation. That is why
// we can separate the ship and the weapon whenever we want.

public interface IWeapon
{
    string Name { get; }
    float Cooldown { get; }   // seconds between two shots
    Color Tint { get; }       // color shown on the ship while equipped
    void Fire(IProjectileSpawner spawner, Vector3 position, Quaternion rotation);
}