using System.Collections;
using UnityEngine;

/// <summary>One gun on a hardpoint: where bullets come out, and its visuals.</summary>
public class GunBarrel : MonoBehaviour
{
    [SerializeField] Transform muzzle;
    [Tooltip("Switched on for a moment when firing. The flash model is its child.")]
    [SerializeField] GameObject flashLight;
    [SerializeField] Transform flashModel;
    [SerializeField] Animator animator;

    static readonly int FireParameter = Animator.StringToHash("Fire");

    Quaternion restRotation;

    public Transform Muzzle => muzzle;

    void Awake() => restRotation = transform.localRotation;

    /// <summary>Swivels the whole gun towards a direction, but never far from how it is mounted.</summary>
    /// <param name="direction">In world space. Null turns it back to its mount.</param>
    public void AimAt(Vector3? direction, float maxAngle, float degreesPerSecond)
    {
        var wanted = restRotation;
        if (direction.HasValue)
        {
            // Relative to the aircraft, so that its own turns don't make the guns lag behind
            Vector3 rest = restRotation * Vector3.forward;
            Vector3 local = transform.parent.InverseTransformDirection(direction.Value);
            Vector3 limited = Vector3.RotateTowards(rest, local.normalized, maxAngle * Mathf.Deg2Rad, 0);
            wanted = Quaternion.FromToRotation(rest, limited) * restRotation;
        }
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, wanted, degreesPerSecond * Time.deltaTime);
    }

    public void SetFiring(bool firing, float animationSpeed)
    {
        animator.speed = firing ? animationSpeed : 1f;
        animator.SetBool(FireParameter, firing);
    }

    public IEnumerator Flash(float scale, float duration)
    {
        flashModel.localScale = Vector3.one * (scale * Random.Range(1f, 3f));
        flashLight.SetActive(true);
        yield return new WaitForSeconds(duration);
        flashLight.SetActive(false);
    }
}
