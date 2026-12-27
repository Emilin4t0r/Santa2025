using DG.Tweening;
using UnityEngine;

/// <summary>Rearms all weapons of whoever flies into it or shoots it.</summary>
public class Gift : MonoBehaviour
{
    [Tooltip("Share of the speed that is left after each physics step. Lower = stronger slowdown.")]
    [SerializeField] float horizontalDamp = 0.9999f;
    public GameObject collectParticle;

    /// <summary>Which one it is in an online match.</summary>
    public int Number { get; set; }

    Rigidbody rb;
    GameObject parachute;
    bool touchedGround, collected;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        parachute = transform.Find("Parachute").gameObject;
    }

    void Update()
    {
        // Swings a little under the parachute, depending on its speed
        if (!touchedGround) transform.localEulerAngles = rb.linearVelocity;
    }

    void FixedUpdate()
    {
        if (!touchedGround && !rb.isKinematic) rb.linearVelocity *= horizontalDamp;
    }

    public void Launch(Vector3 impulse)
    {
        rb.isKinematic = false;
        rb.AddForce(impulse, ForceMode.Impulse);
        // The parachute opens slowly
        DOTween.To(() => horizontalDamp, x => horizontalDamp = x, 0.99f, 10f).SetEase(Ease.InExpo).SetLink(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag(GameTags.Ground)) return;
        touchedGround = true;
        Destroy(parachute);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        // Only the collider on the root of the aircraft counts. The radar cone is a collider too.
        // Bullets count for whoever fired them. Enemies have nothing to rearm.
        if (!other.TryGetComponent(out PlayerAircraft player)
            && other.TryGetComponent(out Bullet bullet) && bullet.Owner != null)
            player = bullet.Owner.GetComponent<PlayerAircraft>();
        if (player == null) return;

        // Online every pilot reports their own catch, and the host decides who was first
        if (OnlineMatch.Instance == null) Collect(player);
        else if (player.IsLocal) OnlineMatch.Instance.RequestGift(this, player);
    }

    /// <param name="player">Null if they are gone by now.</param>
    public void Collect(PlayerAircraft player)
    {
        if (collected) return;
        collected = true;
        if (player != null) Rearm(player);
        Destroy(Instantiate(collectParticle, transform.position, transform.rotation), 3f);
        Destroy(gameObject);
    }

    public static void Rearm(PlayerAircraft player)
    {
        player.Weapons.RearmAll();
        if (player.IsLocal)
        {
            Notifications.Show("- All weapons rearmed! -");
            SoundSpawner.SpawnSound(player.transform.position, null, Sfx.GiftPickup, 0, 0);
        }
    }
}
