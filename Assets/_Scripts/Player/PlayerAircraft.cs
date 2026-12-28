using System.Collections;
using UnityEngine;

/// <summary>
/// Root of a player's aircraft. Knows all of its parts, so that the HUD, weapons and cameras inside
/// the prefab ask their own aircraft instead of a global one. Several can exist in one scene;
/// only code outside of the prefab should need Local.
/// </summary>
[DefaultExecutionOrder(-80)]
[RequireComponent(typeof(Combatant), typeof(PilotInput), typeof(AirplaneController))]
public class PlayerAircraft : MonoBehaviour
{
    const float TerrainWarningInterval = 2f;
    const float WreckLifetime = 10f;

    /// <summary>The aircraft flown on this computer. Null before it spawns and after it dies.</summary>
    public static PlayerAircraft Local { get; private set; }

    [Tooltip("Death scene that replaces the aircraft.")]
    [SerializeField] GameObject plrDeathPrefab;
    [Tooltip("What the other players see instead. It has no camera.")]
    [SerializeField] GameObject copyDeathPrefab;

    [Header("Terrain warning")]
    [SerializeField] float terrainWarningDist;
    [SerializeField] float terrainWarningDistDown;

    [Header("Launch")]
    [Tooltip("Newtons of extra push out of the ramp.")]
    [SerializeField] float launchBoostForce = 60000f;
    [SerializeField] float launchBoostTime = 2f;

    AircraftPhysics physics;
    AircraftCollision wheels;
    AudioSource engineLoop;
    float nextTerrainWarning;

    /// <summary>Flown on this computer: has camera shake, sound warnings and a score that counts here.</summary>
    public bool IsLocal { get; private set; }
    /// <summary>2D for the own aircraft, 3D for those of other players.</summary>
    public float SoundBlend => IsLocal ? 0 : 1;
    /// <summary>False during the countdown: no engine, no controls and no weapons.</summary>
    public bool HasPower { get; private set; }

    public PilotInput Input { get; private set; }
    public Combatant Combatant { get; private set; }
    public AirplaneController Controller { get; private set; }
    public Rigidbody Body { get; private set; }
    public WeaponsRig Weapons { get; private set; }
    public Radar Radar { get; private set; }
    public HUD Hud { get; private set; }
    BracketController bracket;

    /// <summary>Who the radar bracket is locked on, or null. Copies have no radar, but know the target of the original.</summary>
    public Combatant LockedTarget => !IsLocal ? Combatant.Target : bracket != null ? bracket.LockedTarget : null;

    void Awake()
    {
        Input = GetComponent<PilotInput>();
        Combatant = GetComponent<Combatant>();
        Controller = GetComponent<AirplaneController>();
        Body = GetComponent<Rigidbody>();
        physics = GetComponent<AircraftPhysics>();
        engineLoop = GetComponent<AudioSource>();
        wheels = GetComponentInChildren<AircraftCollision>(true);
        Weapons = GetComponentInChildren<WeaponsRig>(true);
        Radar = GetComponentInChildren<Radar>(true);
        Hud = GetComponentInChildren<HUD>(true);
        bracket = GetComponentInChildren<BracketController>(true);

        Controller.enabled = false;
        physics.enabled = false;
        engineLoop.Stop();

        // Online it is not known yet who flies this. NetworkAircraft calls Initialize then.
        if (!TryGetComponent(out NetworkAircraft _)) Initialize(true, GameSession.Loadout);
    }

    /// <param name="local">Whether it is flown on this computer.</param>
    /// <param name="loadout">Null or without weapons takes the default one, for example when the scene was started directly in the editor.</param>
    public void Initialize(bool local, Loadout loadout)
    {
        IsLocal = local;
        if (local)
        {
            Local = this;
            GameSession.LastScore = 0;
            Combatant.ScoreChanged += score => GameSession.LastScore = score;
        }
        else
        {
            // Moved by the network
            Body.isKinematic = true;
            Body.interpolation = RigidbodyInterpolation.None;
            engineLoop.spatialBlend = 1;
        }
        Weapons.Equip(loadout != null && loadout.HasOffensiveWeapon(Weapons.Catalog) ? loadout : DefaultLoadout());
        Weapons.Arm(this);
        Combatant.Health.Damaged += OnDamaged;
        Combatant.Health.Died += OnDied;
    }

    void Start()
    {
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.JetIgnition, SoundBlend, 0, 0.3f);

        var match = MatchController.Instance;
        if (match == null || match.State == MatchState.Running) PowerUp();
        else match.StateChanged += OnMatchStateChanged;
    }

    void OnDestroy()
    {
        if (Local == this) Local = null;
        if (MatchController.Instance != null) MatchController.Instance.StateChanged -= OnMatchStateChanged;
    }

    void OnMatchStateChanged(MatchState state)
    {
        if (state == MatchState.Running) PowerUp();
    }

    void PowerUp()
    {
        if (HasPower) return;
        HasPower = true;
        Controller.thrustPercent = 1;
        engineLoop.Play();
        if (!IsLocal) return;

        Controller.enabled = true;
        physics.enabled = true;
        ShakeCamera(5, 15, 2.5f);
        TooltipSpawner.Show(Tooltip.Throttle);
        StartCoroutine(LaunchBoost());
    }

    IEnumerator LaunchBoost()
    {
        // Level, because the nose points up or down on the ramp
        Vector3 direction = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        var step = new WaitForFixedUpdate();
        for (float t = 0; t < launchBoostTime; t += Time.fixedDeltaTime)
        {
            Body.AddForce(direction * launchBoostForce);
            yield return step;
        }
    }

    void Update()
    {
        if (Input.Current.SelfDestruct)
            Combatant.Health.ApplyDamage(new DamageInfo(float.MaxValue, null));
    }

    void FixedUpdate()
    {
        if (IsLocal) WarnAboutTerrain();
    }

    void WarnAboutTerrain()
    {
        if (!HasPower || wheels.IsGrounded || Time.time < nextTerrainWarning) return;

        Vector3 velocity = Body.linearVelocity;
        if (velocity.sqrMagnitude < 0.0001f) return;

        int ground = GameLayers.GroundMask;
        if (Physics.Raycast(transform.position, velocity, terrainWarningDist, ground)
            && Physics.Raycast(transform.position, Vector3.down, terrainWarningDistDown, ground))
        {
            nextTerrainWarning = Time.time + TerrainWarningInterval;
            SoundSpawner.SpawnSound(transform.position, transform, Sfx.Terrain, 0, 0);
        }
    }

    /// <summary>Does nothing on aircraft of other players.</summary>
    public void ShakeCamera(ShakeSettings shake) => ShakeCamera(shake.magnitude, shake.roughness, shake.fadeOut);

    public void ShakeCamera(float magnitude, float roughness, float fadeOutTime)
    {
        var shaker = EZCameraShake.CameraShaker.Instance;
        if (IsLocal && shaker != null) shaker.ShakeOnce(magnitude, roughness, 0, fadeOutTime);
    }

    void OnDamaged(DamageInfo info) => ShakeCamera(2.5f, 10, 0.3f);

    void OnDied(DamageInfo info)
    {
        // Online everybody gets a message, see OnlineMatch
        if (IsLocal && OnlineMatch.Instance == null) Notifications.ShowOwnDeath(info.Attacker, info.Weapon);
        if (IsLocal) Instantiate(plrDeathPrefab, transform.position, Quaternion.identity);
        else
        {
            Destroy(Instantiate(copyDeathPrefab, transform.position, transform.rotation), WreckLifetime);
            SoundSpawner.SpawnSound(transform.position, null, Sfx.EnemyExplode, 1, 0.1f, 1f);
            Helpers.ExplosionSound(transform.position);
        }
        if (MatchController.Instance != null) MatchController.Instance.OnPlayerDied(this);
        else Destroy(gameObject);
    }

    /// <summary>The first weapon that fits on every hardpoint.</summary>
    Loadout DefaultLoadout()
    {
        var loadout = new Loadout();
        foreach (var hardpoint in Weapons.Hardpoints)
        {
            var options = Weapons.Catalog.ForSize(hardpoint.Size);
            if (options.Count > 0) loadout.Set(hardpoint.Id, options[0].id);
        }
        return loadout;
    }
}
