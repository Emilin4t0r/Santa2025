using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Warns when somebody has this aircraft in their sights or fires, and points the rear camera at them.</summary>
public class ThreatWarning : MonoBehaviour
{
    // So the text doesn't flicker when somebody only sweeps past
    const float LockFlashDelay = 0.25f;
    const float FireWarningTime = 1f;

    [Tooltip("ENEMY LOCK text.")]
    [SerializeField] TextMeshProUGUI enemyLock;
    [Tooltip("ENEMY FIRING text.")]
    [SerializeField] TextMeshProUGUI enemyLaunch;
    [Tooltip("Seconds between flashes.")]
    [SerializeField] float lockFlashInterval = 0.5f;
    [SerializeField] float fireFlashInterval = 0.15f;

    PlayerAircraft player;
    RearCamera rearCamera;
    AudioSource lockSound;
    Coroutine lockFlash, fireFlash;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        rearCamera = player.GetComponentInChildren<RearCamera>(true);
        enemyLock.gameObject.SetActive(false);
        enemyLaunch.gameObject.SetActive(false);
        player.Combatant.GunThreatsChanged += UpdateLockWarning;
        player.Combatant.FiredUpon += OnFiredUpon;
        UpdateLockWarning();
    }

    void Update()
    {
        if (!player.HasPower || fireFlash != null) return;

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

    void OnFiredUpon(Combatant attacker)
    {
        if (fireFlash != null || lockFlash == null) return;
        if (player.Weapons.Countermeasures.Ammo > 0) TooltipSpawner.Show(Tooltip.Flare);
        rearCamera.Track(attacker);
        fireFlash = StartCoroutine(FlashFire());
    }

    IEnumerator FlashFire()
    {
        SoundSpawner.SpawnSound(player.transform.position, player.transform, Sfx.RwrMissile, 0, 0, 0.8f);
        var pause = new WaitForSeconds(fireFlashInterval);
        for (float end = Time.time + FireWarningTime; Time.time < end;)
        {
            enemyLaunch.gameObject.SetActive(!enemyLaunch.gameObject.activeSelf);
            yield return pause;
        }
        enemyLaunch.gameObject.SetActive(false);
        fireFlash = null;
    }
}
