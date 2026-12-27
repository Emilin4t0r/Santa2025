using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LogicTests
{
    [Test]
    public void LoadoutSurvivesJson()
    {
        var loadout = new Loadout();
        loadout.Set("RL", "arquebus");
        loadout.Set("LL", "longbow");
        loadout.Set("RL", "landsknecht");
        loadout.Set("LL", null);

        var copy = Loadout.FromJson(loadout.ToJson());

        Assert.AreEqual("landsknecht", copy.Get("RL"));
        Assert.IsNull(copy.Get("LL"));
        Assert.AreEqual(1, copy.Slots.Count);
    }

    [Test]
    public void ClonedLoadoutIsIndependent()
    {
        var loadout = new Loadout();
        loadout.Set("RL", "arquebus");
        loadout.Clone().Set("RL", "longbow");
        Assert.AreEqual("arquebus", loadout.Get("RL"));
    }

    [Test]
    public void InterceptMeetsTheTarget()
    {
        var shooter = new Vector3(10, 0, -5);
        var target = new Vector3(400, 100, 600);
        var velocity = new Vector3(-120, 10, 60);

        Assert.IsTrue(Ballistics.TryGetIntercept(shooter, 1000, target, velocity, out var point));

        float bulletTime = Vector3.Distance(shooter, point) / 1000;
        Assert.Less(Vector3.Distance(target + velocity * bulletTime, point), 0.1f);
    }

    [Test]
    public void InterceptOfFasterTargetFallsBackToItsPosition()
    {
        var target = new Vector3(0, 0, 100);
        Assert.IsFalse(Ballistics.TryGetIntercept(Vector3.zero, 50, target, Vector3.forward * 200, out var point));
        Assert.AreEqual(target, point);
    }

    [Test]
    public void ScoreTableStaysSortedAndShort()
    {
        var table = new ScoreTable();
        foreach (float score in new[] { 50f, 200f, 100f, 200f }) table.Add("P" + score, score, 3);

        CollectionAssert.AreEqual(new[] { 200f, 200f, 100f }, table.Entries.Select(e => e.score));
        Assert.IsFalse(table.Accepts(99, 3));
        Assert.IsTrue(table.Accepts(101, 3));
    }

    [Test]
    public void OldScoresAreStillReadable()
    {
        // Decimal comma and decimal point, because the old format used the system language
        var table = ScoreTable.ParseLegacy("SANTA;1234,5;ELF;99.5;");
        Assert.AreEqual(2, table.Entries.Count);
        Assert.AreEqual(1234.5f, table.Entries[0].score);
        Assert.AreEqual("ELF", table.Entries[1].name);
    }
}
