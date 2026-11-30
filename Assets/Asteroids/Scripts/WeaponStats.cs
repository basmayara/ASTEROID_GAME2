using System.Collections.Generic;
using UnityEngine;

public class WeaponStats
{
    public string Name { get; }
    public float Cooldown { get; }
    public Color Tint { get; }
    public int BulletCount { get; }     // how many bullets per shot
    public float SpreadAngle { get; }   // degrees between two bullets

    public WeaponStats(string name, float cooldown, Color tint, int bulletCount, float spreadAngle)
    {
        Name = name;
        Cooldown = cooldown;
        Tint = tint;
        BulletCount = bulletCount;
        SpreadAngle = spreadAngle;
    }

    // The catalog: the list of weapons of the game.
    public static readonly WeaponStats Single = new WeaponStats("Single shot", 0.25f, Color.white, 1, 0f);
    public static readonly WeaponStats Triple = new WeaponStats("Triple shot", 0.4f, new Color(0.4f, 0.9f, 1f), 3, 12f);

    // Add a line here (for example a 5-bullet shotgun) and the game has a new weapon.
    public static readonly IReadOnlyList<WeaponStats> Defaults = new List<WeaponStats> { Single, Triple };
}