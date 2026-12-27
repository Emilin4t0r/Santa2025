using UnityEngine;

public class Horizon : MonoBehaviour
{
    Transform aircraft;

    void Start() => aircraft = GetComponentInParent<PlayerAircraft>().transform;

    void LateUpdate()
    {
        var angles = transform.localEulerAngles;
        angles.z = -aircraft.localEulerAngles.z;
        transform.localEulerAngles = angles;
    }
}
