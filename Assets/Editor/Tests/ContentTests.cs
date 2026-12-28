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
    public void WeaponStatsMatchTheirGroup()
    {
        foreach (var weapon in Rig.Catalog.Weapons)
        {
            Type type = weapon.group switch
            {
                WeaponGroup.IRMissiles or WeaponGroup.RadarMissiles => typeof(GuidedMissileStats),
                WeaponGroup.SwarmMissiles => typeof(SwarmMissileStats),
                WeaponGroup.Countermeasures => typeof(FlareStats),
                _ => typeof(GunStats)
            };
            Assert.IsInstanceOf(type, weapon.stats, $"{weapon.name} needs {type.Name}");
            if (weapon.stats is MissileStats missile) Assert.LessOrEqual(missile.fuseRadius, missile.damageRadius, $"{weapon.name} explodes out of reach of its target");
        }
        // They are fired by the same system
        foreach (var group in Rig.Catalog.Weapons.GroupBy(w => w.group))
            Assert.AreEqual(1, group.Select(w => w.stats).Distinct().Count(), $"{group.Key}: all weapons need the same stats");
    }

    [Test]
    public void EveryWeaponHasAKillName()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:WeaponStats"))
        {
            var stats = AssetDatabase.LoadAssetAtPath<WeaponStats>(AssetDatabase.GUIDToAssetPath(guid));
            Assert.IsNotEmpty(stats.killName ?? "", stats.name);
            // It is sent as a FixedString32Bytes
            Assert.LessOrEqual(System.Text.Encoding.UTF8.GetByteCount(stats.killName), Unity.Collections.FixedString32Bytes.UTF8MaxLengthInBytes, stats.name);
        }
    }

    [Test]
    public void EnemiesHaveGunStats() =>
        Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Prefabs/EnemySanta.prefab").GetComponent<EnemyAircraft>().GunStats);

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
    public void HudShapesDrawSomething()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:HUDShape"))
        {
            var shape = AssetDatabase.LoadAssetAtPath<HUDShape>(AssetDatabase.GUIDToAssetPath(guid));
            Assert.IsNotNull(shape.style, $"{shape.name} has no style");
            using var mesh = new UnityEngine.UI.VertexHelper();
            shape.Draw(mesh, new Rect(-50, -50, 100, 100), Color.white);
            Assert.Greater(mesh.currentIndexCount, 0, $"{shape.name} is empty");
            var vertex = new UIVertex();
            for (int i = 0; i < mesh.currentVertCount; i++)
            {
                mesh.PopulateUIVertex(ref vertex, i);
                Assert.Less(vertex.position.magnitude, 200, $"{shape.name} has a broken corner");
            }
        }
    }

    [Test]
    public void HudGraphicsHaveShapes()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Prefabs" }))
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            foreach (var graphic in prefab.GetComponentsInChildren<HUDGraphic>(true))
                Assert.IsNotNull(graphic.Shape, $"{prefab.name}: {graphic.name} has no shape");
            foreach (var styled in prefab.GetComponentsInChildren<HUDStyled>(true))
                Assert.IsNotNull(new SerializedObject(styled).FindProperty("style").objectReferenceValue, $"{prefab.name}: {styled.name} has no style");
        }
    }

    [Test]
    public void HudTextsFollowAStyle()
    {
        var aircraft = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Prefabs/Aircraft.prefab");
        foreach (var canvas in aircraft.GetComponentInChildren<HUDTurnOn>(true).GetComponentsInChildren<Canvas>(true))
        foreach (var text in canvas.GetComponentsInChildren<TMPro.TMP_Text>(true))
        {
            Assert.IsNotNull(text.GetComponent<HUDStyled>(), $"{text.name} needs a HUDStyled");
            Assert.AreEqual("HUD Text", text.fontSharedMaterial.name, $"{text.name} can't glow without the HUD Text material");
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
