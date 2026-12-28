using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public enum Tooltip { FireMissile, Flaps, Gift, RadarMissile, LeadIndicator, Flare, Throttle }

/// <summary>Teaches the controls. Every tooltip shows up once per match, except where it repeats. They can be switched off.</summary>
public class TooltipSpawner : MonoBehaviour
{
    const float HiddenX = -350f;
    const float MoveTime = 0.5f;

    static TooltipSpawner instance;

    public float lifetime = 3f;
    public GameObject tt_firemsl, tt_flaps, tt_gift, tt_radarmsl, tt_lead, tt_flare, tt_throttle;

    readonly HashSet<Tooltip> shown = new();

    void Awake() => instance = this;

    /// <param name="repeat">Also if it was shown before.</param>
    public static void Show(Tooltip tooltip, bool repeat = false)
    {
        if (instance == null || !Settings.ShowTooltips) return;
        if (instance.shown.Add(tooltip) || repeat) instance.Spawn(tooltip);
    }

    void Spawn(Tooltip tooltip)
    {
        // Only one at a time
        StopAllCoroutines();
        foreach (Transform child in transform) Destroy(child.gameObject);

        var instance = Instantiate(GetPrefab(tooltip), transform);
        StartCoroutine(Animate(instance.GetComponentInChildren<Mask>().transform.GetChild(0)));
        Destroy(instance, lifetime + 1); // a little longer, so the tween can finish
    }

    IEnumerator Animate(Transform content)
    {
        var position = content.localPosition;
        content.localPosition = new Vector3(HiddenX, position.y, position.z);
        content.DOLocalMoveX(0, MoveTime).SetLink(content.gameObject);
        yield return new WaitForSeconds(lifetime - MoveTime);
        if (content != null) content.DOLocalMoveX(HiddenX, MoveTime).SetLink(content.gameObject);
    }

    GameObject GetPrefab(Tooltip tooltip) => tooltip switch
    {
        Tooltip.FireMissile => tt_firemsl,
        Tooltip.Flaps => tt_flaps,
        Tooltip.Gift => tt_gift,
        Tooltip.RadarMissile => tt_radarmsl,
        Tooltip.LeadIndicator => tt_lead,
        Tooltip.Flare => tt_flare,
        _ => tt_throttle
    };
}
