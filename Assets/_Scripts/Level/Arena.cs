using UnityEngine;

/// <summary>Marks the middle of the play area. AI aircraft fly towards it when they get to a wall.</summary>
public class Arena : MonoBehaviour
{
    static Arena instance;

    public static Vector3 Centre => instance != null ? instance.transform.position : Vector3.zero;

    void Awake() => instance = this;
}
