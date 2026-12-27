using UnityEngine;

/// <summary>Plays a whoosh when this aircraft passes the local player at high speed.</summary>
public class FlybyDetector : MonoBehaviour
{
    const float Cooldown = 5f;

    public float flybySpeedThreshold = 100f;
    [Tooltip("Metres in front of the player where it already counts as passing.")]
    public float soundTriggeringOffset = 0.2f;
    public float flybyTriggerDistance;

    Combatant self;
    bool wasInFront;
    float nextSoundTime;

    void Awake() => self = GetComponent<Combatant>();

    void Update()
    {
        var player = PlayerAircraft.Local;
        if (player == null) return;

        Vector3 relative = transform.position - player.transform.position;
        if (relative.magnitude > flybyTriggerDistance)
        {
            wasInFront = false;
            return;
        }

        float ahead = Vector3.Dot(player.transform.forward, relative);
        if (wasInFront && ahead < soundTriggeringOffset && Time.time > nextSoundTime
            && (self.Velocity - player.Combatant.Velocity).magnitude >= flybySpeedThreshold)
        {
            nextSoundTime = Time.time + Cooldown;
            SoundSpawner.SpawnSound(transform.position, transform, Sfx.JetFlyby, 1, 0.35f, 0.6f);
        }
        wasInFront = ahead > 0;
    }
}
