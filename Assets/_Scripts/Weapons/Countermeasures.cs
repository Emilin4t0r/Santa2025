using System.Collections.Generic;
using UnityEngine;

/// <summary>Flares. Always ready, no matter which weapon is selected.</summary>
public class Countermeasures : WeaponSystem
{
    public GameObject launchParticle;

    readonly List<Flare> flares = new();
    float nextTimeToFire;

    public override bool IsSelectable => false;

    public override void Reload()
    {
        flares.Clear();
        flares.AddRange(GetComponentsInChildren<Flare>());
        Ammo = flares.Count;
    }

    void Update()
    {
        if (!CanOperate || !Owner.Input.Current.LaunchFlares) return;

        if (flares.Count == 0) PlayEmptyClick();
        else if (Time.time > nextTimeToFire) Launch();
    }

    void Launch()
    {
        var stats = (FlareStats)Stats;
        nextTimeToFire = Time.time + stats.fireRate;
        Instantiate(launchParticle, flares[0].transform.position, Quaternion.identity);

        for (int i = 0; i < stats.flaresPerLaunch && flares.Count > 0; i++)
        {
            var flare = flares[0];
            flares.RemoveAt(0);
            flare.transform.SetParent(null);
            flare.TurnOn(stats.launchForce);
            Destroy(flare.gameObject, stats.flareLifetime);
            Owner.ShakeCamera(stats.launchShake);
            SoundSpawner.SpawnSound(transform.position, transform, Sfx.Flares, 0.2f, 0.6f);
        }

        Ammo = flares.Count;
        Owner.Combatant.DropDecoy();
    }
}
