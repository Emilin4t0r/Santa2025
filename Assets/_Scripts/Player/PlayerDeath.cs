using UnityEngine;

/// <summary>Death scene of the player. MatchController takes care of what happens next.</summary>
public class PlayerDeath : MonoBehaviour
{
    static PlayerDeath current;

    public Transform camPivot, santaModel;

    void Awake() => current = this;

    /// <summary>Ends the death scene, when the player gets a new aircraft.</summary>
    public static void Clear()
    {
        if (current != null) Destroy(current.gameObject);
    }

    void Start()
    {
        SoundSpawner.SpawnSound(transform.position, null, Sfx.EnemyExplode, 0, 0.1f, 1f);
        Helpers.ExplosionSound(transform.position);
    }

    void Update() => camPivot.LookAt(santaModel);
}
