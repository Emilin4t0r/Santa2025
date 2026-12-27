using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Sets off a row of explosions as soon as it is activated.</summary>
public class ExplosionsTimer : MonoBehaviour
{
    public List<GameObject> explosions;
    public float timeBetweenExplosions;

    IEnumerator Start()
    {
        var step = new WaitForSeconds(timeBetweenExplosions);
        foreach (var explosion in explosions)
        {
            explosion.SetActive(true);
            Helpers.ExplosionSound(transform.position);
            yield return step;
        }
    }
}
