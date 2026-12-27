using System.Collections.Generic;
using UnityEngine;

/// <summary>Flares. Always ready, no matter which weapon is selected.</summary>
public class Countermeasures : WeaponSystem
{
    const int FlaresPerLaunch = 2;
    const float FlareLifetime = 10f;

    [Tooltip("Seconds between launches.")]
    public float fireRate;
    public float launchForce = 10;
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
        nextTimeToFire = Time.time + fireRate;
        Instantiate(launchParticle, flares[0].transform.position, Quaternion.identity);

        for (int i = 0; i < FlaresPerLaunch && flares.Count > 0; i++)
        {
            var flare = flares[0];
            flares.RemoveAt(0);
            flare.transform.SetParent(null);
            flare.TurnOn(launchForce);
            Destroy(flare.gameObject, FlareLifetime);
            Owner.ShakeCamera(0.4f, 15, 0.5f);
            SoundSpawner.SpawnSound(transform.position, transform, Sfx.Flares, 0.2f, 0.6f);
        }

        Ammo = flares.Count;
        Owner.Combatant.DropDecoy();
    }
}
