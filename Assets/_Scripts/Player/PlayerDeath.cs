using UnityEngine;

/// <summary>Death scene of the player. MatchController takes care of what happens next.</summary>
public class PlayerDeath : MonoBehaviour
{
    public Transform camPivot, santaModel;

    void Start()
    {
        SoundSpawner.SpawnSound(transform.position, null, Sfx.EnemyExplode, 0, 0.1f, 1f);
        Helpers.ExplosionSound(transform.position);
    }

    void Update() => camPivot.LookAt(santaModel);
}
