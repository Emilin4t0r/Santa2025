using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Speed, altitude, throttle, health, flaps and flares.</summary>
public class FlightInfo : MonoBehaviour
{
    const float MetresPerSecondToKmh = 3.6f;

    public TextMeshProUGUI spd, alt, thr, hp, flp, flares;
    public Image hpImg;
    public Slider thrSlider, hpSlider;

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
        float good = health / 100f;
        hpImg.color = new Color(1 - good, good, good, 0.75f);
    }
}
