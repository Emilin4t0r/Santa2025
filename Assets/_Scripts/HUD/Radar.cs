using System.Collections.Generic;
using UnityEngine;

/// <summary>Trigger volume in front of the aircraft. Everybody inside is a contact with a tracker on the HUD.</summary>
public class Radar : MonoBehaviour
{
    // An aircraft that was shot down is still in the trigger for a moment after it was moved away
    const float IgnoreAfterRespawn = 1f;

    public GameObject radarTrackerUIPrefab;
    public GameObject radarTrackersParentUI;
    [Tooltip("The contact closest to this is picked when locking.")]
    [SerializeField] RectTransform crosshair;

    readonly List<Combatant> contacts = new();
    readonly Dictionary<Combatant, RadarTracker> trackers = new();
    PlayerAircraft player;

    public IReadOnlyList<Combatant> Contacts => contacts;

    void Awake() => player = GetComponentInParent<PlayerAircraft>();

    void OnTriggerEnter(Collider other) => TryAdd(other);

    // Also catches whoever respawns inside the volume
    void OnTriggerStay(Collider other) => TryAdd(other);

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Combatant combatant)) Remove(combatant);
    }

    void OnDestroy()
    {
        foreach (var contact in contacts)
            if (contact != null) contact.Health.Died -= OnContactDied;
    }

    void FixedUpdate()
    {
        for (int i = contacts.Count - 1; i >= 0; i--)
            if (contacts[i] == null || !contacts[i].isActiveAndEnabled) Remove(contacts[i]);
    }

    public bool Contains(Combatant combatant) => contacts.Contains(combatant);

    /// <summary>The tracker on the HUD that belongs to a contact, or null.</summary>
    public RadarTracker GetTracker(Combatant contact) =>
        contact != null && trackers.TryGetValue(contact, out var tracker) ? tracker : null;

    /// <summary>The contact nearest to the middle of the HUD, or null.</summary>
    public Combatant ClosestToCrosshair()
    {
        Combatant closest = null;
        float best = float.PositiveInfinity;
        foreach (var contact in contacts)
        {
            float distance = Vector2.Distance(crosshair.anchoredPosition, trackers[contact].Rect.anchoredPosition);
            if (distance >= best) continue;
            best = distance;
            closest = contact;
        }
        return closest;
    }

    void TryAdd(Collider other)
    {
        // Only the collider on the root counts, so that leaving with one of several doesn't end the contact
        if (!other.TryGetComponent(out Combatant combatant) || combatant == player.Combatant || !combatant.IsAlive || Contains(combatant)) return;
        if (Time.time < combatant.RespawnedAt + IgnoreAfterRespawn) return;

        var tracker = Instantiate(radarTrackerUIPrefab, radarTrackersParentUI.transform).GetComponent<RadarTracker>();
        tracker.Initialize(player, combatant);
        contacts.Add(combatant);
        trackers.Add(combatant, tracker);
        combatant.Health.Died += OnContactDied;
        SoundSpawner.SpawnSound(player.transform.position, player.transform, Sfx.ThreatFlash, 0, 0, 0.5f);
    }

    void OnContactDied(DamageInfo info)
    {
        for (int i = contacts.Count - 1; i >= 0; i--)
            if (contacts[i].Health.IsDead || contacts[i].RespawnedAt >= Time.time) Remove(contacts[i]);
    }

    void Remove(Combatant combatant)
    {
        if (!contacts.Remove(combatant)) return;
        if (combatant != null) combatant.Health.Died -= OnContactDied;
        if (trackers.Remove(combatant, out var tracker) && tracker != null) Destroy(tracker.gameObject);
    }
}
