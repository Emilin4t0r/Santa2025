using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Speed, altitude, throttle, health, flaps and flares.</summary>
public class FlightInfo : MonoBehaviour
{
    const float MetresPerSecondToKmh = 3.6f;
    const float HealthBarAlpha = 0.75f;

    public TextMeshProUGUI spd, alt, thr, hp, flp, flares;
    public Image hpImg;
    public Slider thrSlider, hpSlider;
    [Tooltip("Colours of the health bar when full and when empty.")]
    [SerializeField] HUDStyle healthyStyle, dangerStyle;

    PlayerAircraft player;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        flares.transform.parent.gameObject.SetActive(player.Weapons.Countermeasures.Ammo > 0);
    }

    void Update()
    {
        var controller = player.Controller;
        float health = player.Combatant.Health.Percent;

        spd.text = $"SPD: {(int)(player.Body.linearVelocity.magnitude * MetresPerSecondToKmh):D4} km/h";
        alt.text = $"ALT: {(int)player.transform.position.y:D4} m";
        thr.text = $"THR: {(int)(controller.thrustPercent * 100)}%";
        hp.text = $"HP: {Mathf.CeilToInt(health)}%";
        flp.text = controller.FlapsOut ? " FLAPS: ON" : " FLAPS: OFF";
        flares.text = player.Weapons.Countermeasures.Ammo.ToString("0");

        thrSlider.value = controller.thrustPercent;
        hpSlider.value = health;
        var color = Color.Lerp(dangerStyle.color, healthyStyle.color, health / 100f);
        color.a = HealthBarAlpha;
        hpImg.color = color;
    }
}
