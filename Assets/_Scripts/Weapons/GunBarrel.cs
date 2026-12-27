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
    // Where it follows to, without the sway
    Quaternion aim;

    public Transform Muzzle => muzzle;

    void Awake() => restRotation = aim = transform.localRotation;

    /// <summary>Swivels the whole gun towards a direction, but never far from how it is mounted.</summary>
    /// <param name="direction">In world space. Null turns it back to its mount.</param>
    /// <param name="sway">Added on top, however fast it is. Degrees up and right.</param>
    public void AimAt(Vector3? direction, float maxAngle, float degreesPerSecond, Vector2 sway)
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
        aim = Quaternion.RotateTowards(aim, wanted, degreesPerSecond * Time.deltaTime);
        if (sway == Vector2.zero)
        {
            transform.localRotation = aim;
            return;
        }
        // While it turns back after auto aim was switched off, it may be outside of the limit already
        float limit = Mathf.Max(maxAngle, Quaternion.Angle(restRotation, aim));
        transform.localRotation = Quaternion.RotateTowards(restRotation, aim * Quaternion.Euler(-sway.x, sway.y, 0), limit);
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
