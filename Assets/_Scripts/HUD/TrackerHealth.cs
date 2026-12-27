using DG.Tweening;
using UnityEngine;

/// <summary>Thin health line under a radar tracker. Grows for a moment when hit.</summary>
public class TrackerHealth : DamageBar
{
    const float RestHeight = 1f, HitHeight = 100f;

    RectTransform bar;

    protected override void OnReset()
    {
        if (bar == null) bar = Slider.GetComponent<RectTransform>();
        bar.sizeDelta = new Vector2(bar.sizeDelta.x, RestHeight);
    }

    protected override void AddToAnimation(Sequence sequence, float quarter)
    {
        float width = bar.sizeDelta.x;
        sequence.Insert(0, bar.DOSizeDelta(new Vector2(width, HitHeight), quarter).SetEase(Ease.Linear));
        sequence.Insert(quarter * 3, bar.DOSizeDelta(new Vector2(width, RestHeight), quarter).SetEase(Ease.Linear));
    }
}
