using UnityEngine;

/// <summary>Camera of the rear view globe. Zooms in on whoever it tracks.</summary>
public class RearCamera : MonoBehaviour
{
    const float FreeFieldOfView = 20f;
    const float DistanceToFieldOfView = 1f / 120f;
    const float MinFieldOfView = 0.5f;
    const float StaticDuration = 0.4f;

    public TVStatic tvStatic;

    Camera cam;
    Quaternion restRotation;

    /// <summary>Null while it just looks back.</summary>
    public Combatant Target { get; private set; }

    void Awake()
    {
        cam = GetComponent<Camera>();
        restRotation = transform.localRotation;
    }

    void LateUpdate()
    {
        if (Target == null) return;
        transform.LookAt(Target.transform);
        cam.fieldOfView = Mathf.Max(MinFieldOfView, Vector3.Distance(transform.position, Target.transform.position) * DistanceToFieldOfView);
    }

    /// <param name="target">Null to look straight back again.</param>
    public void Track(Combatant target)
    {
        if (Target == target) return;
        Target = target;
        if (target == null)
        {
            transform.localRotation = restRotation;
            cam.fieldOfView = FreeFieldOfView;
        }
        tvStatic.Play(StaticDuration);
    }
}
