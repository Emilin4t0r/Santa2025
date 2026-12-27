using DG.Tweening;
using UnityEngine;

/// <summary>Rearms all weapons of whoever flies into it or shoots it.</summary>
public class Gift : MonoBehaviour
{
    [Tooltip("Share of the speed that is left after each physics step. Lower = stronger slowdown.")]
    [SerializeField] float horizontalDamp = 0.9999f;
    public GameObject collectParticle;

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

        collected = true;
        player.Weapons.RearmAll();
        if (player.IsLocal)
        {
            Notifications.Show("- All weapons rearmed! -");
            SoundSpawner.SpawnSound(transform.position, null, Sfx.GiftPickup, 0, 0);
        }
        Destroy(Instantiate(collectParticle, transform.position, transform.rotation), 3f);
        Destroy(gameObject);
    }
}
