using System.Collections;
using UnityEngine;

public class EntranceRamp : MonoBehaviour
{
    const float OpenAngle = 2.5f;

    public float timeBeforeGateOpen;
    [Tooltip("Degrees per second. Negative, because the gate opens towards 0.")]
    public float gateOpenSpeed;
    public Transform gatePivot;

    float openTime = float.PositiveInfinity;

    IEnumerator Start()
    {
        yield return MatchController.WaitForBegin();
        openTime = Time.time + timeBeforeGateOpen;
    }

    void Update()
    {
        if (Time.time < openTime) return;

        // Clamped, or one long frame could turn it past 0 and it would never stop
        var angles = gatePivot.localEulerAngles;
        angles.z = Mathf.Max(OpenAngle, angles.z + gateOpenSpeed * Time.deltaTime);
        gatePivot.localEulerAngles = angles;
        if (angles.z <= OpenAngle) enabled = false;
    }
}
