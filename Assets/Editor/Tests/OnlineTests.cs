using System.Linq;
using NUnit.Framework;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;

/// <summary>Finds online content that is set up incompletely. Without it a match only fails once a second player joins.</summary>
public class OnlineTests
{
    static NetworkManager Network => Resources.Load<OnlineSession>("OnlineSession").GetComponent<NetworkManager>();

    [Test]
    public void SessionPrefabIsComplete()
    {
        var config = Network.NetworkConfig;
        Assert.IsNotNull(config.NetworkTransport);
        Assert.IsTrue(config.ConnectionApproval, "Without approval anybody could enter a running match");
        Assert.IsTrue(config.EnableSceneManagement);
    }

    [Test]
    public void AircraftAreRegistered()
    {
        var prefabs = Network.NetworkConfig.Prefabs.NetworkPrefabsLists.SelectMany(list => list.PrefabList).Select(p => p.Prefab).ToList();
        Assert.IsTrue(prefabs.Any(p => p.TryGetComponent(out NetworkAircraft _)), "The aircraft of players");
        Assert.IsTrue(prefabs.Any(p => p.TryGetComponent(out NetworkEnemy _)), "The aircraft of the AI");
        foreach (var prefab in prefabs)
        {
            Assert.IsTrue(prefab.TryGetComponent(out NetworkCombatant _), prefab.name);
            Assert.AreEqual(PrefabAssetType.Variant, PrefabUtility.GetPrefabAssetType(prefab), $"{prefab.name} has to follow the single player prefab");
        }
    }

    [Test]
    public void CockpitIsInactiveUntilThePilotIsKnown()
    {
        var aircraft = Network.NetworkConfig.Prefabs.NetworkPrefabsLists.SelectMany(list => list.PrefabList).Select(p => p.Prefab).First(p => p.TryGetComponent(out NetworkAircraft _));
        Assert.IsEmpty(aircraft.GetComponentsInChildren<Camera>().Select(c => c.name), "Every player would look through these cameras");
        Assert.IsEmpty(aircraft.GetComponentsInChildren<AudioListener>().Select(l => l.name));
        Assert.IsEmpty(aircraft.GetComponentsInChildren<HUD>().Select(h => h.name));
    }

    [Test]
    public void EveryLoadoutCanBeSent()
    {
        var rig = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Prefabs/Weapons/Weapons.prefab").GetComponent<WeaponsRig>();
        var loadout = new Loadout();
        foreach (var hardpoint in rig.Hardpoints)
            loadout.Set(hardpoint.Id, rig.Catalog.ForSize(hardpoint.Size).OrderByDescending(w => w.id.Length).First().id);
        Assert.LessOrEqual(loadout.ToJson().Length, NetworkAircraft.MaxLoadoutLength);
    }

    [TestCase("  santa ", "SANTA")]
    [TestCase("<size=900>X", "SIZE=900X")]
    [TestCase("a very long name indeed", "A VERY LONG")]
    [TestCase("", "SANTA")]
    [TestCase(null, "SANTA")]
    public void NamesAreCleaned(string name, string expected) => Assert.AreEqual(expected, OnlineSession.CleanName(name));

    [TestCase(0, 1)]
    [TestCase(12, 12)]
    [TestCase(99, 30)]
    public void MatchLengthStaysInRange(int minutes, int expected)
    {
        int before = GameSession.MatchMinutes;
        GameSession.MatchMinutes = minutes;
        Assert.AreEqual(expected, GameSession.MatchMinutes);
        GameSession.MatchMinutes = before;
    }

    [Test]
    public void DamageRouteDecides()
    {
        var thing = new GameObject().AddComponent<Health>();
        var route = new Route();
        thing.DamageRoute = route;
        thing.ApplyDamage(new DamageInfo(30, null));
        Assert.AreEqual(100, thing.Current, "Nothing may happen before the host has agreed");
        thing.Take(route.last);
        Assert.AreEqual(70, thing.Current);
        UnityEngine.Object.DestroyImmediate(thing.gameObject);
    }

    [Test]
    public void DamageKeepsItsWeapon()
    {
        var thing = new GameObject().AddComponent<Health>();
        string weapon = null;
        thing.Died += info => weapon = info.Weapon;
        thing.Take(new DamageInfo(1000, null, "RADAR MISSILE"));
        Assert.AreEqual("RADAR MISSILE", weapon);
        UnityEngine.Object.DestroyImmediate(thing.gameObject);
    }

    [Test]
    public void TrailsAreOnlyForTheOthers()
    {
        var aircraft = Network.NetworkConfig.Prefabs.NetworkPrefabsLists.SelectMany(list => list.PrefabList).Select(p => p.Prefab).First(p => p.TryGetComponent(out NetworkAircraft _));
        Assert.IsEmpty(aircraft.GetComponentsInChildren<TrailRenderer>().Select(t => t.name), "The pilot would fly through their own trails");
        Assert.AreEqual(3, aircraft.GetComponentsInChildren<TrailRenderer>(true).Count(t => t.transform.parent.name == "Trails"), "Two wingtips and the engine");
    }

    class Route : IDamageRoute
    {
        public DamageInfo last;
        void IDamageRoute.Route(DamageInfo info) => last = info;
    }
}
