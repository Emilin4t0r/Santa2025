using UnityEngine;

public class JetExhaust : MonoBehaviour
{
    public Light exhaustLight;
    public ParticleSystem flameParticle;
    public AudioSource flyingSound;

    static readonly Color FlameColor = new(1f, 0.8431373f, 0.1411765f);

    float baseVolume;
    AirplaneController controller;

    void Start()
    {
        controller = GetComponentInParent<AirplaneController>();
        baseVolume = flyingSound.volume;
        var player = GetComponentInParent<PlayerAircraft>();
        if (player != null && !player.IsLocal) flyingSound.spatialBlend = 1;
    }

    void FixedUpdate()
    {
        float throttle = controller.thrustPercent;
        exhaustLight.intensity = throttle;

        var main = flameParticle.main;
        var color = FlameColor;
        color.a = throttle / 3;
        main.startColor = color;

        flyingSound.pitch = 0.8f + throttle / 3;
        flyingSound.volume = Mathf.Max(baseVolume * throttle, 0.1f);
    }
}
