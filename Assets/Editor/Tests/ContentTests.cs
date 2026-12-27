using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Finds content that was set up incompletely, for example a new weapon without a prefab.</summary>
public class ContentTests
{
    const string WeaponsPrefab = "Assets/_Prefabs/Weapons/Weapons.prefab";

    static WeaponsRig Rig => AssetDatabase.LoadAssetAtPath<GameObject>(WeaponsPrefab).GetComponent<WeaponsRig>();

    [Test]
    public void WeaponDefinitionsAreComplete()
    {
        var weapons = Rig.Catalog.Weapons;
        CollectionAssert.AllItemsAreUnique(weapons.Select(w => w.id));
        foreach (var weapon in weapons)
        {
            Assert.IsNotEmpty(weapon.id, weapon.name);
            Assert.IsNotEmpty(weapon.displayName, weapon.name);
            Assert.IsNotNull(weapon.prefab, weapon.name);
            Assert.IsNotNull(weapon.preview, weapon.name);
        }
    }

    [Test]
    public void WeaponPrefabsMatchTheirGroup()
    {
        foreach (var weapon in Rig.Catalog.Weapons)
        {
            Type part = weapon.group switch
            {
                WeaponGroup.IRMissiles or WeaponGroup.RadarMissiles => typeof(Missile),
                WeaponGroup.SwarmMissiles => typeof(SwarmMissile),
                WeaponGroup.Countermeasures => typeof(Flare),
                _ => typeof(GunBarrel)
            };
            Assert.IsNotNull(weapon.prefab.GetComponentInChildren(part, true), $"{weapon.name} needs a {part.Name}");
        }
    }

    [Test]
    public void MissilesAreComplete()
    {
        foreach (var weapon in Rig.Catalog.Weapons)
        foreach (var missile in weapon.prefab.GetComponentsInChildren<MissileBase>(true))
        {
            Assert.IsNotNull(missile.rotator, $"{weapon.name}: {missile.name} has no rotator");
            Assert.IsNotNull(missile.pointLight, $"{weapon.name}: {missile.name} has no light");
            Assert.IsNotNull(missile.explosion, $"{weapon.name}: {missile.name} has no explosion");
        }
    }

    [Test]
    public void EveryGroupHasOneSystem()
    {
        var groups = Rig.GetComponentsInChildren<WeaponSystem>(true).Select(s => s.Group);
        CollectionAssert.AreEquivalent(Enum.GetValues(typeof(WeaponGroup)).Cast<WeaponGroup>(), groups);
    }

    [Test]
    public void HardpointIdsAreUnique()
    {
        var ids = Rig.Hardpoints.Select(h => h.Id).ToArray();
        Assert.AreEqual(8, ids.Length);
        CollectionAssert.AllItemsAreUnique(ids);
        CollectionAssert.DoesNotContain(ids, "");
    }

    [Test]
    public void EverySoundUsedInCodeExists()
    {
        var clips = Resources.Load<GameObject>("GameServices").GetComponentInChildren<SoundLibrary>(true).sounds.Select(c => c.name).ToArray();
        foreach (var field in typeof(Sfx).GetFields())
            CollectionAssert.Contains(clips, field.GetRawConstantValue(), "Sfx." + field.Name);
    }

    [Test]
    public void PrefabsHaveNoMissingScripts()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Prefabs", "Assets/Resources" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssertNoMissingScripts(AssetDatabase.LoadAssetAtPath<GameObject>(path), path);
        }
    }

    [Test]
    public void ScenesHaveNoMissingScripts()
    {
        foreach (var entry in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            // Previews, so that running the tests doesn't close the open scene
            var scene = EditorSceneManager.OpenPreviewScene(entry.path);
            try
            {
                foreach (var root in scene.GetRootGameObjects()) AssertNoMissingScripts(root, entry.path);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }

    static void AssertNoMissingScripts(GameObject root, string path)
    {
        foreach (var child in root.GetComponentsInChildren<Transform>(true))
            Assert.Zero(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject), $"Missing script on {path}: {child.name}");
    }
}
