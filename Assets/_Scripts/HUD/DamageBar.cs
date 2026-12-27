using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Health bar that flashes and shows the damage whenever its owner is hit.</summary>
public abstract class DamageBar : MonoBehaviour
{
    [SerializeField] HUDStyle barStyle;
    public Color damageColor;
    public TextMeshProUGUI damageText;
    [Tooltip("Seconds for one hit animation.")]
    [SerializeField] protected float hitDuration = 0.35f;

    Health health;
    Image fill;
    Sequence hitAnimation;

    protected Slider Slider { get; private set; }

    /// <summary>Starts showing somebody's health. Null stops.</summary>
    public void Bind(Health newHealth)
    {
        if (health != null) health.Damaged -= OnDamaged;
        health = newHealth;
        if (health == null) return;
        health.Damaged += OnDamaged;
        Refresh();
    }

    void OnEnable()
    {
        HUDStyle.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        HUDStyle.Changed -= Refresh;
        hitAnimation?.Kill();
    }

    void OnDestroy()
    {
        Bind(null);
    }

    /// <summary>Shows the current value without any animation.</summary>
    void Refresh()
    {
        hitAnimation?.Kill();
        if (Slider == null)
        {
            Slider = GetComponentInChildren<Slider>(true);
            fill = Slider.fillRect.GetComponent<Image>();
        }
        fill.color = barStyle.color;
        damageText.enabled = true;
        damageText.alpha = 0;
        OnReset();
        if (health == null) return;
        Slider.value = health.Percent;
        OnValueShown(Slider.value);
    }

    void OnDamaged(DamageInfo info)
    {
        if (!isActiveAndEnabled || health.IsDead) return;

        // Finish the previous hit first, so quick hits start from the right value
        float before = Slider.value;
        hitAnimation?.Kill();
        fill.color = barStyle.color;
        OnReset();
        damageText.text = "-" + info.Amount.ToString("0");

        float quarter = hitDuration / 4;
        hitAnimation = DOTween.Sequence().SetLink(gameObject)
            .Insert(0, damageText.DOFade(1, quarter))
            .Insert(0, DOVirtual.Float(before, health.Percent, hitDuration, value =>
            {
                Slider.value = value;
                OnValueShown(value);
            }).SetEase(Ease.Linear))
            .Insert(0, fill.DOColor(damageColor, quarter).SetEase(Ease.OutExpo))
            .Insert(quarter * 3, fill.DOColor(barStyle.color, quarter).SetEase(Ease.InExpo))
            .Insert(quarter * 3, damageText.DOFade(0, quarter));
        AddToAnimation(hitAnimation, quarter);
    }

    protected virtual void OnReset() { }
    protected virtual void OnValueShown(float percent) { }
    protected virtual void AddToAnimation(Sequence sequence, float quarter) { }
}
