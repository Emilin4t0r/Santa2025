using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Warns when somebody has this aircraft in their sights, and much louder about missiles on their way.
/// Points the rear camera at whoever it is. Guns don't raise the missile alarm.
/// </summary>
public class ThreatWarning : MonoBehaviour
{
    // So the text doesn't flicker when somebody only sweeps past
    const float LockFlashDelay = 0.25f;
    // So the alarm doesn't stutter when a missile turns around
    const float InboundHoldTime = 0.3f;
    const float FlareHintInterval = 6f;

    [Tooltip("ENEMY LOCK text.")]
    [SerializeField] TextMeshProUGUI enemyLock;
    [Tooltip("MSL INBOUND text.")]
    [SerializeField] TextMeshProUGUI missileInbound;
    [Tooltip("Seconds between flashes.")]
    [SerializeField] float lockFlashInterval = 0.5f;
    [SerializeField] float inboundFlashInterval = 0.12f;

    PlayerAircraft player;
    RearCamera rearCamera;
    AudioSource lockSound, inboundSound;
    Coroutine lockFlash, inboundFlash;
    float inboundUntil, nextFlareHint;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        rearCamera = player.GetComponentInChildren<RearCamera>(true);
        enemyLock.gameObject.SetActive(false);
        missileInbound.gameObject.SetActive(false);
        player.Combatant.GunThreatsChanged += UpdateLockWarning;
        UpdateLockWarning();
    }

    void Update()
    {
        var missiles = player.Combatant.IncomingMissiles;
        UpdateMissileWarning(player.HasPower && missiles.Count > 0);
        if (!player.HasPower) return;

        if (missiles.Count > 0 && missiles[0].Owner != null)
        {
            rearCamera.Track(missiles[0].Owner);
            return;
        }

        // Keep watching the same attacker for as long as they are after us
        var attackers = player.Combatant.Attackers;
        if (attackers.Count == 0) rearCamera.Track(null);
        else if (rearCamera.Target == null || !Contains(attackers, rearCamera.Target)) rearCamera.Track(attackers[0]);
    }

    static bool Contains(System.Collections.Generic.IReadOnlyList<Combatant> list, Combatant item)
    {
        for (int i = 0; i < list.Count; i++)
            if (list[i] == item) return true;
        return false;
    }

    void UpdateLockWarning()
    {
        bool threatened = player.Combatant.GunThreats.Count > 0;
        if (threatened && lockFlash == null)
        {
            lockSound = SoundSpawner.SpawnSoundLoop(player.transform.position, player.transform, Sfx.RwrLock, 0, 0.55f);
            lockFlash = StartCoroutine(FlashLock());
        }
        else if (!threatened && lockFlash != null)
        {
            StopCoroutine(lockFlash);
            lockFlash = null;
            SoundSpawner.EndLoop(ref lockSound);
            enemyLock.gameObject.SetActive(false);
        }
    }

    IEnumerator FlashLock()
    {
        enemyLock.gameObject.SetActive(true);
        yield return new WaitForSeconds(LockFlashDelay);
        var pause = new WaitForSeconds(lockFlashInterval);
        while (true)
        {
            enemyLock.gameObject.SetActive(!enemyLock.gameObject.activeSelf);
            yield return pause;
        }
    }

    void UpdateMissileWarning(bool inbound)
    {
        if (inbound) inboundUntil = Time.time + InboundHoldTime;
        bool warn = Time.time < inboundUntil;

        if (inbound && player.Weapons.Countermeasures.Ammo > 0 && Time.time > nextFlareHint)
        {
            nextFlareHint = Time.time + FlareHintInterval;
            TooltipSpawner.Show(Tooltip.Flare, repeat: true);
        }

        if (warn == (inboundFlash != null)) return;
        if (warn)
        {
            inboundSound = SoundSpawner.SpawnSoundLoop(player.transform.position, player.transform, Sfx.MissileInbound, 0, 0.8f);
            inboundFlash = StartCoroutine(FlashInbound());
        }
        else
        {
            StopCoroutine(inboundFlash);
            inboundFlash = null;
            SoundSpawner.EndLoop(ref inboundSound);
            missileInbound.gameObject.SetActive(false);
        }
    }

    IEnumerator FlashInbound()
    {
        var pause = new WaitForSeconds(inboundFlashInterval);
        while (true)
        {
            missileInbound.gameObject.SetActive(!missileInbound.gameObject.activeSelf);
            yield return pause;
        }
    }
}
