using UnityEngine;

/// <summary>Dial with arrows towards whoever is attacking.</summary>
public class TargetDirectionIndicator : MonoBehaviour
{
    public Transform arrowU, arrowD, arrowL, arrowR;
    public GameObject threatText;
    public float threatFlashFrequency;
    [Tooltip("Minimum component ratio to activate an arrow")]
    [Range(0f, 1f)] public float threshold = 0.5f;

    PlayerAircraft player;
    float nextFlash;

    void Start()
    {
        player = GetComponentInParent<PlayerAircraft>();
        Clear();
    }

    void Update()
    {
        var attackers = player.Combatant.Attackers;
        if (!player.HasPower || attackers.Count == 0)
        {
            if (threatText.activeSelf || AnyArrow) Clear();
            return;
        }

        Vector3 direction = transform.InverseTransformDirection(attackers[0].transform.position - transform.position);
        float side = Mathf.Abs(direction.x), front = Mathf.Abs(direction.z);
        bool showFront = front >= side * threshold, showSide = side >= front * threshold;
        SetArrows(showFront && direction.z > 0, showFront && direction.z < 0, showSide && direction.x < 0, showSide && direction.x > 0);

        if (Time.time < nextFlash) return;
        nextFlash = Time.time + threatFlashFrequency;
        threatText.SetActive(!threatText.activeSelf);
        if (threatText.activeSelf)
            SoundSpawner.SpawnSound(transform.position, transform.parent, Sfx.RwrTarget, 0, 0f, 0.75f);
    }

    bool AnyArrow => arrowU.gameObject.activeSelf || arrowD.gameObject.activeSelf || arrowL.gameObject.activeSelf || arrowR.gameObject.activeSelf;

    void Clear()
    {
        SetArrows(false, false, false, false);
        threatText.SetActive(false);
    }

    void SetArrows(bool up, bool down, bool left, bool right)
    {
        arrowU.gameObject.SetActive(up);
        arrowD.gameObject.SetActive(down);
        arrowL.gameObject.SetActive(left);
        arrowR.gameObject.SetActive(right);
    }
}
