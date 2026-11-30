using System;
using System.Collections.Generic;

// =====================================================================
// The class that MANAGES the weapons: it holds the LIST, the current weapon and the upgrades.
// Plain C# (no Unity objects), so it is easy to test.
//
// SOLID: S (only manages weapons), O (the catalog and the upgrades come from OUTSIDE,
// so we add weapons without editing this class).
// =====================================================================
public class WeaponManager
{
    readonly List<IWeapon> baseWeapons = new List<IWeapon>();            // the list of weapons
    readonly List<Func<IWeapon, IWeapon>> upgrades;                      // the decorators to apply
    int weaponIndex;                                                     // which weapon is equipped
    int upgradeLevel;                                                    // how many upgrades are active

    public IWeapon Current { get; private set; }                         // base weapon + its decorators
    public event Action<IWeapon> Changed;                                // announced when Current changes

    public WeaponManager(IEnumerable<WeaponStats> catalog, IEnumerable<Func<IWeapon, IWeapon>> upgrades)
    {
        // For each characteristics entry we INSTANTIATE one weapon and put it in the list.
        foreach (WeaponStats stats in catalog)
            baseWeapons.Add(new Weapon(stats));

        if (baseWeapons.Count == 0)
            throw new ArgumentException("The weapon catalog is empty.");

        this.upgrades = new List<Func<IWeapon, IWeapon>>(upgrades);
        Rebuild();
    }

    // Next weapon. "%" makes the index loop: 0, 1, 0, 1...
    public void NextWeapon()
    {
        weaponIndex = (weaponIndex + 1) % baseWeapons.Count;
        Rebuild();
    }

    // Next upgrade level: 0 (none), 1 (first decorator), 2 (two decorators), then back to 0.
    public void NextUpgrade()
    {
        upgradeLevel = (upgradeLevel + 1) % (upgrades.Count + 1);
        Rebuild();
    }

    // Back to the first weapon, with no upgrade.
    public void Reset()
    {
        weaponIndex = 0;
        upgradeLevel = 0;
        Rebuild();
    }

    // Builds the current weapon: the base weapon, wrapped by the active decorators.
    void Rebuild()
    {
        IWeapon weapon = baseWeapons[weaponIndex];

        for (int i = 0; i < upgradeLevel; i++)
            weapon = upgrades[i](weapon); // wrap it: this is the Decorator pattern in action

        Current = weapon;
        if (Changed != null) Changed(Current);
    }
}