using System.Collections.Generic;
using UnityEngine;

/// <summary>Launches unguided swarm missiles for as long as the trigger is held.</summary>
public class SwarmMissiles : WeaponSystem
{
    readonly List<SwarmMissile> missiles = new();
    float nextTimeToFire;

    public override void Reload()
    {
        missiles.Clear();
        missiles.AddRange(GetComponentsInChildren<SwarmMissile>(true));
        Ammo = missiles.Count;
    }

    public override void LaunchCopy(int number, Combatant target)
    {
        if (missiles.Count == 0) return;
        var missile = missiles[0];
        missiles.RemoveAt(0);
        LaunchMissileCopy(missile, number, target);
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
            var stats = (SwarmMissileStats)Stats;
            nextTimeToFire = Time.time + stats.fireRate;
            var missile = missiles[0];
            missiles.RemoveAt(0);
            LaunchMissile(missile, null);
            Ammo = missiles.Count;
            Owner.ShakeCamera(stats.launchShake);
        }
    }
}
