using UnityEngine;
using UnityEngine.UI;

/// <summary>Boot animation of the HUD.</summary>
public class HUDTurnOn : MonoBehaviour
{
    const string BootState = "HUDTurnOn";

    public Graphic mainHudMask;
    public GameObject loadHUD;

    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetTrigger("TurnOn");
        mainHudMask.color = new Color(1, 1, 1, 0);
    }

    void Update()
    {
        var state = animator.GetCurrentAnimatorStateInfo(0);
        if (!state.IsName(BootState) || state.normalizedTime < 1f) return;
        loadHUD.SetActive(false);
        mainHudMask.color = Color.white;
        enabled = false;
    }
}
