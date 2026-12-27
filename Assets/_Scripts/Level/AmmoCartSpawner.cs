using System.Collections;
using UnityEngine;

/// <summary>Carts start far outside and fly over the middle, from any direction around the arena.</summary>
public class AmmoCartSpawner : MonoBehaviour
{
    const float CartLifetime = 30f;

    public GameObject ammoCartPrefab;
    public float spawnInterval;

    float nextSpawnTime = float.PositiveInfinity;

    IEnumerator Start()
    {
        yield return MatchController.WaitForBegin();
        nextSpawnTime = Time.time + spawnInterval;
    }

    void Update()
    {
        if (Time.time < nextSpawnTime) return;
        nextSpawnTime = Time.time + spawnInterval;

        float direction = Random.Range(0f, 360f);
        if (OnlineMatch.Instance == null) Spawn(direction);
        else if (OnlineMatch.Instance.IsServer) OnlineMatch.Instance.SendCart(direction);
    }

    /// <param name="direction">Around the arena, in degrees.</param>
    /// <returns>The gift on the cart.</returns>
    public Gift Spawn(float direction)
    {
        var rotation = transform.rotation * Quaternion.Euler(0, direction, 0);
        var cart = Instantiate(ammoCartPrefab, transform.position, rotation, transform);
        Destroy(cart, CartLifetime);
        SoundSpawner.SpawnSound(transform.position, transform, Sfx.GiftAnnounce);
        TooltipSpawner.Show(Tooltip.Gift);
        return cart.GetComponentInChildren<Gift>();
    }
}
