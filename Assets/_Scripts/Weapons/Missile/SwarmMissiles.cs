using System.Collections.Generic;
using UnityEngine;

/// <summary>Launches unguided swarm missiles for as long as the trigger is held.</summary>
public class SwarmMissiles : WeaponSystem
{
    [Tooltip("Seconds between launches.")]
    public float fireRate;

    readonly List<SwarmMissile> missiles = new();
    float nextTimeToFire;

    public override void Reload()
    {
        missiles.Clear();
        missiles.AddRange(GetComponentsInChildren<SwarmMissile>(true));
        Ammo = missiles.Count;
    }

    void Update()
    {
        if (!CanOperate || !IsSelected) return;

        var input = Owner.Input.Current;
        if (missiles.Count == 0)
        {
            if (input.FirePressed) PlayEmptyClick();
        }
        else if (input.FireHeld && Time.time > nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            var missile = missiles[0];
            missiles.RemoveAt(0);
            missile.Launch(Owner.Combatant, null);
            Ammo = missiles.Count;
            Owner.ShakeCamera(0.4f, 15, 0.5f);
        }
    }
}
