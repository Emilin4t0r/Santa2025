using DG.Tweening;
using UnityEngine;

public class AmmoCart : MonoBehaviour
{
    public float moveSpeed;
    public GameObject gift;
    public GameObject parachute;

    void Update() => transform.Translate(Vector3.forward * (moveSpeed * Time.deltaTime));

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameTags.AmmoGiftSpawner)) DropGift();
    }

    void DropGift()
    {
        // The gift may already have been shot on the cart, or dropped
        if (gift == null || gift.transform.parent == null) return;

        gift.transform.parent = null;
        gift.transform.localEulerAngles = new Vector3(270, 0, 0);
        gift.GetComponent<Gift>().Launch(transform.forward * (moveSpeed * 100));
        parachute.transform.DOScale(1, 5).SetEase(Ease.InExpo).SetLink(parachute);
    }
}
