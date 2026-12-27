using UnityEngine;

/// <summary>
/// Flies an AI aircraft: chases a random combatant, breaks off now and then or when hit, and comes back.
/// Avoiding the ground and the arena walls always goes first.
/// </summary>
[RequireComponent(typeof(Combatant))]
public class EnemyPilot : MonoBehaviour
{
    public enum AIState { Chase, Disengage, Reengage }

    const float FullSpeedDistance = 100f;
    const float ProbeHeight = 5f;
    const float GroundProbeLength = 40000f;
    const float DisengageYaw = 40f;

    [Header("Movement")]
    public float maxSpeed = 200f;
    public float moveAcceleration = 10f;
    [Tooltip("Degrees per second.")]
    public float maxTurnRate = 30f;

    [Header("Obstacle Avoidance")]
    [Tooltip("How far in front of the jet to look.")]
    public float forwardProbeDistance = 200f;
    [Tooltip("Escape if there will be less room than this above the ground.")]
    public float groundClearanceThreshold = 50;
    [Tooltip("Seconds to fly away from the ground. Twice as long for walls, to not get stuck at the edge.")]
    public float escapeDuration = 2.0f;

    [Header("Disengage / Re-engage")]
    [Tooltip("Chance per second to break off while in range.")]
    public float disengageChancePerSecond = 0.12f;
    [Tooltip("Only break off when closer than this.")]
    public float minDistBeforeDisengage = 800f;
    [Tooltip("Seconds to fly straight away.")]
    public float disengageDuration = 2.5f;
    [Tooltip("How much farther away it wants to be before it chases again.")]
    public float reengageDistanceMultiplier = 1.6f;
    public float reengageExtraDistance = 100f;
    [Tooltip("Seconds between voluntary disengages.")]
    public float minTimeBetweenDisengages = 6f;

    Combatant self;
    Rigidbody body;
    AIState state;
    float speed, lastYaw, timer, escapeTimer, lastDisengageTime;
    float breakOffDistance;
    Vector3 breakOffPosition, breakOffDirection, escapeDirection;

    public AIState State => state;
    /// <summary>Degrees turned in the last physics step. Used for banking.</summary>
    public float TurnAmount { get; private set; }

    void Awake()
    {
        self = GetComponent<Combatant>();
        body = GetComponent<Rigidbody>();
        self.Decoyed += BreakOff;
    }

    void Start() => ResetFlight();

    /// <summary>Back to how it starts the match. Call after a respawn.</summary>
    public void ResetFlight()
    {
        state = AIState.Chase;
        speed = 0;
        escapeTimer = 0;
        lastDisengageTime = float.NegativeInfinity;
        lastYaw = transform.localEulerAngles.y;
        if (self.IsControlledHere) PickTarget();
    }

    /// <summary>Lets go of the target and flies away from it. Does nothing without a target.</summary>
    public void BreakOff()
    {
        var target = self.Target;
        if (target == null || !self.IsControlledHere) return;

        breakOffPosition = target.transform.position;
        breakOffDistance = Vector3.Distance(transform.position, breakOffPosition);
        var yaw = Quaternion.AngleAxis(Random.Range(-DisengageYaw, DisengageYaw), Vector3.up);
        breakOffDirection = yaw * (transform.position - breakOffPosition);

        self.Target = null;
        state = AIState.Disengage;
        timer = disengageDuration;
    }

    void FixedUpdate()
    {
        if (self.IsControlledHere) Fly();
        float yaw = transform.localEulerAngles.y;
        TurnAmount = Mathf.DeltaAngle(yaw, lastYaw);
        lastYaw = yaw;
    }

    void Fly()
    {
        LookForObstacles();
        if (escapeTimer > 0f) Escape();
        else
            switch (state)
            {
                case AIState.Chase: Chase(); break;
                case AIState.Disengage: Disengage(); break;
                case AIState.Reengage: Reengage(); break;
            }

        UpdateSpeed();
        // Flight is scripted, so hits must not push it off course
        body.linearVelocity = body.angularVelocity = Vector3.zero;
        transform.position += transform.forward * (speed * Time.fixedDeltaTime);
    }

    void UpdateSpeed()
    {
        float desired = maxSpeed;
        if (self.Target != null)
        {
            float distance = Vector3.Distance(transform.position, self.Target.transform.position);
            desired = Mathf.Clamp(maxSpeed * (distance / FullSpeedDistance), maxSpeed / 2f, maxSpeed);
        }
        speed = Mathf.MoveTowards(speed, desired, moveAcceleration * Time.fixedDeltaTime);
    }

    void Chase()
    {
        if (self.Target == null) PickTarget();
        if (self.Target == null) return;

        Vector3 toTarget = self.Target.transform.position - transform.position;
        if (Time.time - lastDisengageTime >= minTimeBetweenDisengages
            && toTarget.magnitude <= minDistBeforeDisengage
            && Random.value < disengageChancePerSecond * Time.fixedDeltaTime)
        {
            BreakOff();
            return;
        }
        TurnTowards(toTarget);
    }

    void Disengage()
    {
        TurnTowards(breakOffDirection);
        timer -= Time.fixedDeltaTime;
        if (timer <= 0f) state = AIState.Reengage;
    }

    void Reengage()
    {
        // Keep some distance before turning around, to not end up circling each other
        float wanted = Mathf.Max(breakOffDistance * reengageDistanceMultiplier + reengageExtraDistance, minDistBeforeDisengage + 50f);
        Vector3 away = transform.position - breakOffPosition;
        if (away.magnitude >= wanted) ReturnToChase();
        else TurnTowards(away);
    }

    void Escape()
    {
        escapeTimer -= Time.fixedDeltaTime;
        TurnTowards(escapeDirection);
        // Disengaging any further could lead out of the arena
        if (state != AIState.Chase) ReturnToChase();
    }

    void ReturnToChase()
    {
        state = AIState.Chase;
        lastDisengageTime = Time.time;
        PickTarget();
    }

    void LookForObstacles()
    {
        Vector3 position = transform.position, forward = transform.forward;

        if (Physics.Raycast(position, forward, forwardProbeDistance, GameLayers.ArenaMask))
        {
            escapeTimer = escapeDuration * 2;
            escapeDirection = Arena.Centre - position;
            return;
        }

        // Something in the way, or not enough room above the ground where it will be
        Vector3 probe = position + forward * forwardProbeDistance;
        bool blocked = Physics.Raycast(position, forward, out var hit, forwardProbeDistance, GameLayers.GroundMask);
        if (!blocked)
            blocked = Physics.Raycast(probe + Vector3.up * ProbeHeight, Vector3.down, out hit, GroundProbeLength, GameLayers.GroundMask)
                      && probe.y - hit.point.y < groundClearanceThreshold;
        if (!blocked) return;

        escapeTimer = escapeDuration;
        escapeDirection = (position - hit.point).normalized + Vector3.up * 0.6f;
        // Don't try to turn around on the spot
        if (Vector3.Dot(escapeDirection.normalized, forward) < 0.05f)
            escapeDirection = forward + Vector3.up * 0.5f;
    }

    void PickTarget()
    {
        Combatant pick = null;
        int candidates = 0;
        foreach (var other in Combatant.All)
        {
            if (other == self || !other.IsAlive) continue;
            // Gives everybody the same chance without building a list
            candidates++;
            if (Random.Range(0, candidates) == 0) pick = other;
        }
        self.Target = pick;
    }

    void TurnTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), maxTurnRate * Time.fixedDeltaTime);
    }

    void OnDrawGizmosSelected()
    {
        if (self == null) return;
        Gizmos.color = escapeTimer > 0 ? Color.white : state == AIState.Chase ? Color.blue : Color.yellow;
        Vector3 direction = escapeTimer > 0 ? escapeDirection.normalized * 200f
            : self.Target != null ? self.Target.transform.position - transform.position
            : breakOffDirection.normalized * 200f;
        Gizmos.DrawRay(transform.position, direction);
    }
}
