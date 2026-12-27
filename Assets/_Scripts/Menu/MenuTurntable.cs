using DG.Tweening;
using UnityEngine;

public class MenuTurntable : MonoBehaviour
{
    const float MenuHeight = -3f, HangarHeight = -4f;

    public float spd;
    public float mouseRotateSpd;
    [HideInInspector] public bool spin;

    bool inHangar;

    void Start() => spin = true;

    void Update()
    {
        if (spin) transform.Rotate(0, spd * Time.deltaTime, 0);
    }

    // Mouse movement is already per frame, so no deltaTime. 60 keeps the speed it had at 60 fps.
    void OnMouseDrag() =>
        transform.Rotate(0, Input.GetAxis("Mouse X") * spd * mouseRotateSpd / 60f, 0);

    public void TogglePosition()
    {
        inHangar = !inHangar;
        spin = !inHangar;
        transform.DOKill();
        if (inHangar)
        {
            transform.DOLocalMoveY(HangarHeight, 1.5f).SetEase(Ease.InOutSine).SetLink(gameObject);
            transform.DORotate(Vector3.zero, 1.5f).SetLink(gameObject);
        }
        else
        {
            transform.DOLocalMoveY(MenuHeight, 1).SetEase(Ease.InOutSine).SetLink(gameObject);
        }
    }
}
