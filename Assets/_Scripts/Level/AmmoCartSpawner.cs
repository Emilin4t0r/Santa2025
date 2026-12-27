using UnityEngine;

/// <summary>Carts start far outside and fly over the middle, from any direction around the arena.</summary>
public class AmmoCartSpawner : MonoBehaviour
{
    const float CartLifetime = 30f;

    public GameObject ammoCartPrefab;
    public float spawnInterval;

    float nextSpawnTime;

    void Start() => nextSpawnTime = Time.time + spawnInterval;

    void Update()
    {
        if (Time.time < nextSpawnTime) return;
        nextSpawnTime = Time.time + spawnInterval;

        var rotation = transform.rotation * Quaternion.Euler(0, Random.Range(0f, 360f), 0);
        Destroy(Instantiate(ammoCartPrefab, transform.position, rotation, transform), CartLifetime);
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.GiftAnnounce);
        TooltipSpawner.Show(Tooltip.Gift);
    }
}
