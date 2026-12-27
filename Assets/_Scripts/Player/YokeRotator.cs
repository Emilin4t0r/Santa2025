using UnityEngine;

public class YokeRotator : MonoBehaviour
{
    const float StickTravel = 75f;
    const float GripTravel = 17.5f;

    public enum YokeType { Left, Right }
    public YokeType yokeType;
    public GameObject yokeRoot, gripRoot;
    public float tiltMultiplier;
    public float xOffset;

    PilotInput input;

    // Null on enemies and in the menu, where the yokes stay centred
    void Start() => input = GetComponentInParent<PilotInput>();

    void Update()
    {
        var frame = input != null ? input.Current : default;
        float side = yokeType == YokeType.Left ? 1 : -1;
        float tilt = (side * frame.Stick.x - frame.Stick.y) * StickTravel * tiltMultiplier;
        transform.localEulerAngles = new Vector3(xOffset + tilt / 2, 0, 0);
        gripRoot.transform.localEulerAngles = new Vector3(0, 0, frame.Pedals * GripTravel);
    }
}
